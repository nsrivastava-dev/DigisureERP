/**
 * voucherJournal.js
 * Interactivity and controller for Journal Voucher Entry screen.
 * Routes: /Finance/Activities/VoucherEntry/*
 */

(function () {
    const BASE = '/Finance/Activities/VoucherEntry';
    let controlSettings = null;
    let lineItems = [];
    let rowIdCounter = 0;
    const isEditMode = new URLSearchParams(window.location.search).get('mode') === 'edit';
    let loadedDataPeriod = 0;   // data period of the opened voucher (read-only)

    let loadedDataPeriodName = ''; // data period name (read-only display)
    let isEditing = false;      // true when an existing voucher is opened
    let loadedVoucherType = ''; // voucher type of the opened voucher (never changed on edit)
    const urlDataPeriod = new URLSearchParams(window.location.search).get('dataPeriod');
    let loadedTxType = 0;       // transaction type of the opened voucher

    document.addEventListener('DOMContentLoaded', async function () {
        await initControlSettings();

        const params = new URLSearchParams(window.location.search);
        const loadVoucherType = params.get('voucherType');
        const loadVoucherNumber = parseInt(params.get('voucherNumber'), 10);
        if (loadVoucherType && loadVoucherNumber) {
            await loadExistingVoucher(loadVoucherType, loadVoucherNumber);
        } else {
            await loadNextVoucherNumber();
        }
        setupEvents();
    });

    async function initControlSettings() {
        try {
            const resp = await fetch(`${BASE}/GetControlSettings`);
            controlSettings = await resp.json();
        } catch (e) { console.error('Error loading control settings:', e); }
    }

    async function loadNextVoucherNumber() {
        if (isEditing) return; // never change number of an existing voucher
        try {
            const dateVal = document.getElementById('txtVoucherDate').value;
            const resp = await fetch(`${BASE}/GetNextVoucherNumber?voucherType=J&date=${encodeURIComponent(dateVal)}`);
            const data = await resp.json();
            document.getElementById('txtVoucherNumber').value = data.nextNumber || '';
        } catch (e) { console.error('Error loading next voucher number:', e); }
    }

    function setupEvents() {
        document.getElementById('txtVoucherDate').addEventListener('change', loadNextVoucherNumber);
        document.getElementById('btnAddDebit').addEventListener('click', () => openAddItemModal('D'));
        document.getElementById('btnAddCredit').addEventListener('click', () => openAddItemModal('C'));
        document.getElementById('btnValidate').addEventListener('click', handleValidate);
        document.getElementById('btnSave').addEventListener('click', handleSave);
        document.getElementById('btnClear').addEventListener('click', resetForm);
    }

    function openAddItemModal(defaultDbCr) {
        VoucherCommon.openDetailEntryModal({
            isJournal: true, rowNumber: lineItems.length + 1, item: null,
            defaultDbCr,
            onApply: async (newItem) => {
                rowIdCounter++;
                newItem.id = rowIdCounter;
                lineItems.push(newItem);
                renderLineItemsTable();
                VoucherCommon.showToast('Item Added', `Line item #${lineItems.length} added successfully.`, true);
                // TDS check — only for Credit lines (Cr to party = payable)
                if (newItem.debitCredit === 'C') await checkAndApplyTdsJournal(newItem);
            }
        });
    }

    async function checkAndApplyTdsJournal(item) {
        if (!item.accountCode || !item.amount || item.tag === 1) return;
        try {
            const resp = await fetch(`${BASE}/GetPartyTdsInfo?accountCode=${encodeURIComponent(item.accountCode)}`);
            if (!resp.ok) return;
            const tds = await resp.json();
            if (!tds || !tds.tdsAcCode || !(tds.tdsRate > 0)) return;

            const tdsAmount = Math.round(item.amount * tds.tdsRate / 100);
            if (tdsAmount <= 0) return;

            const panLine = tds.panNumber ? `<br>PAN: <strong>${tds.panNumber}</strong>` : '';
            const result = await Swal.fire({
                title: 'TDS Deduction',
                html: `Party: <b>${tds.partyName || item.accountName || item.accountCode}</b>${panLine}<br><br>Deduct TDS @ <b>${tds.tdsRate}%</b> = <b>₹${tdsAmount.toLocaleString('en-IN')}</b>?`,
                icon: 'question',
                showCancelButton: true,
                confirmButtonText: 'Yes, Deduct',
                cancelButtonText: 'Skip'
            });
            if (!result.isConfirmed) return;

            // Cr TDS account (tagged)
            rowIdCounter++;
            lineItems.push({
                id: rowIdCounter,
                accountCode: tds.tdsAcCode,
                accountName: `TDS A/c [${tds.tdsAcCode}]`,
                debitCredit: 'C',
                amount: tdsAmount,
                narration1: `TDS @ ${tds.tdsRate}% on ${tds.partyName || item.accountCode}`,
                tag: 1
            });

            // Dr party account (TDS reversal — tagged)
            rowIdCounter++;
            lineItems.push({
                id: rowIdCounter,
                accountCode: item.accountCode,
                accountName: item.accountName,
                debitCredit: 'D',
                amount: tdsAmount,
                narration1: `TDS @ ${tds.tdsRate}% deducted`,
                tag: 1
            });

            renderLineItemsTable();
            VoucherCommon.showToast('TDS Auto-generated', `TDS ₹${tdsAmount.toLocaleString('en-IN')} lines added.`, true);
        } catch (e) {
            console.error('TDS check error:', e);
        }
    }

    function removeLineItem(id) {
        lineItems = lineItems.filter(x => x.id !== id);
        renderLineItemsTable();
    }

    function renderLineItemsTable() {
        const tbody = document.getElementById('tbodyLineItems');
        if (!tbody) return;
        tbody.innerHTML = '';

        if (lineItems.length === 0) {
            tbody.innerHTML = `<tr><td colspan="8" class="text-center py-4 text-muted">
                <i class="bi bi-inbox fs-3 d-block mb-1"></i>
                No journal entries yet. Click <strong>Add Dr Row</strong> or <strong>Add Cr Row</strong> to start.</td></tr>`;
            recalculateTotals();
            return;
        }

        lineItems.forEach((item, index) => {
            const rowNumber = index + 1;
            const tr = document.createElement('tr');
            tr.dataset.id = item.id;
            const isDebit = item.debitCredit === 'D';
            const dbCrBadge = isDebit
                ? '<span class="badge bg-success fw-bold">Dr</span>'
                : '<span class="badge bg-danger fw-bold">Cr</span>';

            let billHtml = '<span class="text-muted small">-</span>';
            if (item.billNo) {
                billHtml = `<span class="badge bg-light text-dark border font-monospace">Bill: ${item.billNo}</span>`;
                if (item.billDate) billHtml += `<br><small class="text-muted">Dt: ${item.billDate}</small>`;
            }

            let ccHtml = '<span class="text-muted small">-</span>';
            if (item.costCentreCode) {
                ccHtml = `<span class="badge bg-info-subtle text-dark border border-info-subtle d-inline-block text-start" style="max-width:100%;white-space:normal;color:#212529 !important;font-weight:600;" data-bs-toggle="tooltip" data-bs-placement="top" title="${item.costCentreName || item.costCentreCode}"><i class="bi bi-diagram-3 me-1"></i>${item.costCentreName || item.costCentreCode}</span>`;
            } else if (item.requiresCostCentre) {
                ccHtml = `<span class="badge bg-danger-subtle text-danger border"><i class="bi bi-exclamation-circle me-1"></i>CC Required</span>`;
            }

            let narrHtml = '<span class="text-muted small">-</span>';
            if (item.narration1) {
                narrHtml = `<div class="small"><div><strong>L1:</strong> ${item.narration1}</div>`;
                if (item.narration2) narrHtml += `<div class="text-muted"><strong>L2:</strong> ${item.narration2}</div>`;
                narrHtml += '</div>';
            }

            const amtClass = isDebit ? 'text-success' : 'text-danger';
            tr.innerHTML = `
                <td class="text-center fw-bold text-muted">${rowNumber}</td>
                <td class="text-center">${dbCrBadge}</td>
                <td>
                    <div class="fw-semibold text-dark">${item.accountName || '<span class="text-danger">Select Account</span>'}</div>
                    <div class="small font-monospace text-muted">[${item.accountCode || '----'}]</div>
                </td>
                <td class="text-end fw-bold font-monospace fs-6 ${amtClass}">${VoucherCommon.formatCurrency(item.amount)}</td>
                <td>${ccHtml}</td>
                <td>${billHtml}</td>
                <td>${narrHtml}</td>
                <td class="text-center">
                    <div class="btn-group btn-group-sm">
                        <button type="button" class="btn btn-outline-primary btn-edit-row" title="Edit"><i class="bi bi-pencil-square"></i></button>
                        <button type="button" class="btn btn-outline-danger btn-remove-row" title="Delete"><i class="bi bi-trash"></i></button>
                    </div>
                </td>`;

            tr.querySelector('.btn-edit-row').addEventListener('click', () => {
                VoucherCommon.openDetailEntryModal({
                    isJournal: true, rowNumber, item, defaultDbCr: item.debitCredit,
                    onApply: (updated) => {
                        Object.assign(item, updated);
                        renderLineItemsTable();
                        VoucherCommon.showToast('Updated', `Line item #${rowNumber} updated.`, true);
                    }
                });
            });
            tr.querySelector('.btn-remove-row').addEventListener('click', () => removeLineItem(item.id));
            tbody.appendChild(tr);
            if (window.bootstrap) tr.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => new bootstrap.Tooltip(el));
        });
        recalculateTotals();
    }

    function recalculateTotals() {
        const totalDr = lineItems.filter(x => x.debitCredit === 'D').reduce((acc, curr) => acc + (parseFloat(curr.amount) || 0), 0);
        const totalCr = lineItems.filter(x => x.debitCredit === 'C').reduce((acc, curr) => acc + (parseFloat(curr.amount) || 0), 0);
        const diff = totalDr - totalCr;

        document.getElementById('lblTotalDr').textContent = VoucherCommon.formatCurrency(totalDr);
        document.getElementById('lblTotalCr').textContent = VoucherCommon.formatCurrency(totalCr);

        const totalsCell = document.getElementById('lblTotalsCell');
        if (totalsCell) totalsCell.textContent = `${VoucherCommon.formatCurrency(totalDr)} / ${VoucherCommon.formatCurrency(totalCr)}`;

        const balanceBadge = document.getElementById('lblBalanceBadge');
        const diffWarning = document.getElementById('lblDifferenceWarning');
        const diffAmount = document.getElementById('lblDifferenceAmount');

        if (Math.abs(diff) < 0.01) {
            if (balanceBadge) { balanceBadge.textContent = 'Balanced ✓'; balanceBadge.className = 'badge bg-success px-3 py-2'; }
            if (diffWarning) diffWarning.classList.add('d-none');
        } else {
            if (balanceBadge) { balanceBadge.textContent = `Difference: ${VoucherCommon.formatCurrency(Math.abs(diff))}`; balanceBadge.className = 'badge bg-danger px-3 py-2'; }
            if (diffWarning) diffWarning.classList.remove('d-none');
            if (diffAmount) diffAmount.textContent = VoucherCommon.formatCurrency(Math.abs(diff));
        }
    }

    function buildSubmissionPayload() {
        const voucherDate = document.getElementById('txtVoucherDate').value;
        const masterNarr = document.getElementById('txtMasterNarration').value.trim();
        const vchNumber = parseInt(document.getElementById('txtVoucherNumber').value, 10) || 0;

        return {
            nature: 2,
            voucherType: isEditing ? loadedVoucherType : 'J',
            voucherNumber: vchNumber,
            voucherDate,
            isEdit: isEditing,
            dataPeriod: loadedDataPeriod,
            transactionType: isEditing && loadedTxType ? loadedTxType : 30,
            masterNarration: masterNarr,
            lineItems: lineItems.map((item, index) => ({
                serialNo: index + 1,
                accountCode: item.accountCode,
                accountName: item.accountName,
                debitCredit: item.debitCredit || 'D',
                amount: item.amount,
                costCentreDetail: item.costCentreDetail || null,
                costCentreCode: item.costCentreCode || null,
                narration1: item.narration1 || null,
                narration2: item.narration2 || null,
                narration3: item.narration3 || null,
                billNo: item.billNo || null,
                billDate: item.billDate || null,
                dueDate: item.dueDate || null,
                poNo: item.poNo || null,
                poDate: item.poDate || null,
                receiptNo: item.receiptNo || null,
                receiptDate: item.receiptDate || null,
                refNo: item.refNo || null,
                refDate: item.refDate || null,
                quantity: item.quantity ?? null,
                tag: item.tag ?? null
            }))
        };
    }

    async function getAntiforgeryToken() {
        const el = document.querySelector('input[name="__RequestVerificationToken"]');
        return el ? el.value : '';
    }

    async function handleValidate() {
        const payload = buildSubmissionPayload();
        try {
            const resp = await fetch(`${BASE}/Validate`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': await getAntiforgeryToken() },
                body: JSON.stringify(payload)
            });
            const result = await resp.json();
            if (result.isValid) {
                VoucherCommon.displayValidationErrors([], 'validationAlertContainer');
                VoucherCommon.showToast('Validation Success', 'Journal entries balanced and valid!', true);
            } else {
                VoucherCommon.displayValidationErrors(result.errors, 'validationAlertContainer');
                VoucherCommon.showToast('Validation Error', `Found ${result.errors.length} error(s). Please review.`, false);
            }
        } catch (e) {
            console.error('Validation error:', e);
            VoucherCommon.showToast('Error', 'Failed to validate: ' + e.message, false);
        }
    }

    async function handleSave() {
        if (lineItems.length === 0) {
            VoucherCommon.showToast('Incomplete', 'Please add at least one journal entry before saving.', false);
            return;
        }
        const saveBtn = document.getElementById('btnSave');
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Saving...';
        try {
            const payload = buildSubmissionPayload();
            const resp = await fetch(`${BASE}/Save`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': await getAntiforgeryToken() },
                body: JSON.stringify(payload)
            });
            const result = await resp.json();
            if (resp.ok && result.success) {
                VoucherCommon.displayValidationErrors([], 'validationAlertContainer');
                VoucherCommon.showToast('Voucher Saved', result.message, true);
                if (isEditing) {
                    // reopen the updated voucher in read-only view
                    setTimeout(() => {
                        window.location.href = window.location.pathname + '?voucherType=' + encodeURIComponent(payload.voucherType) + '&voucherNumber=' + payload.voucherNumber + '&dataPeriod=' + payload.dataPeriod;
                    }, 800);
                    return;
                }
                resetForm();
                await loadNextVoucherNumber();
            } else {
                VoucherCommon.displayValidationErrors(result.errors || [{ message: result.message }], 'validationAlertContainer');
                VoucherCommon.showToast('Save Error', result.message || 'Failed to save voucher.', false);
            }
        } catch (e) {
            console.error('Save error:', e);
            VoucherCommon.showToast('Error', 'Network or server error: ' + e.message, false);
        } finally {
            saveBtn.disabled = false;
            saveBtn.innerHTML = '<i class="bi bi-save2-fill"></i> Save Journal Voucher';
        }
    }

    async function loadExistingVoucher(voucherType, voucherNumber) {
        try {
            const resp = await fetch(`${BASE}/GetVoucherDetails?voucherType=${encodeURIComponent(voucherType)}&voucherNumber=${encodeURIComponent(voucherNumber)}${urlDataPeriod ? '&dataPeriod=' + encodeURIComponent(urlDataPeriod) : ''}`);
            if (!resp.ok) { VoucherCommon.showToast('Not Found', `Voucher ${voucherType}-${voucherNumber} not found.`, false); return; }
            const v = await resp.json();
            loadedDataPeriod = v.dataPeriod || 0;
            loadedDataPeriodName = v.dataPeriodName || '';
            loadedVoucherType = v.voucherType || voucherType;
            loadedTxType = v.transactionType || 0;
            isEditing = true;

            document.getElementById('txtVoucherDate').value = v.voucherDate ? v.voucherDate.substring(0, 10) : '';
            document.getElementById('txtVoucherNumber').value = v.voucherNumber || '';
            document.getElementById('txtMasterNarration').value = v.masterNarration || '';

            lineItems = [];
            rowIdCounter = 0;
            (v.lineItems || []).forEach(item => {
                rowIdCounter++;
                lineItems.push({
                    id: rowIdCounter,
                    accountCode: item.accountCode, accountName: item.accountName,
                    amount: item.amount,
                    debitCredit: item.debitCredit || 'D',
                    costCentreCode: item.costCentreCode, costCentreName: item.costCentreName,
                    costCentreDetail: item.costCentreDetail,
                    narration1: item.narration1, narration2: item.narration2, narration3: item.narration3,
                    billNo: item.billNo,
                    billDate: item.billDate ? item.billDate.substring(0, 10) : null,
                    dueDate: item.dueDate ? item.dueDate.substring(0, 10) : null,
                    poNo: item.poNo, poDate: item.poDate ? item.poDate.substring(0, 10) : null,
                    requiresCostCentre: item.requiresCostCentre,
                    receiptNo: item.receiptNo, receiptDate: item.receiptDate,
                    refNo: item.refNo, refDate: item.refDate,
                    quantity: item.quantity, tag: item.tag
                });
            });
            renderLineItemsTable();
            setViewMode(voucherType, voucherNumber);
            const btnEdit = document.getElementById('btnEnableEdit');
            if (isEditMode && btnEdit) btnEdit.click();
            VoucherCommon.showToast('Voucher Loaded', `Journal Voucher #${voucherNumber} loaded for review.`, true);
        } catch (e) {
            console.error('Error loading voucher:', e);
            VoucherCommon.showToast('Error', 'Could not load voucher: ' + e.message, false);
        }
    }

    // Edit is allowed for vouchers of ANY data period (data period itself stays read-only)
    function canEditThisVoucher() {
        return true;
    }


    function dataPeriodLabel() {

        return loadedDataPeriodName ? `${loadedDataPeriodName} (${loadedDataPeriod})` : `${loadedDataPeriod}`;

    }


    function setViewMode(voucherType, voucherNumber) {
        const footer = document.querySelector('.card-footer');
        if (!footer) return;
        const banner = document.createElement('div');
        banner.className = 'alert alert-info d-flex align-items-center justify-content-between mb-0 py-2 px-3 rounded-0 border-0 border-bottom';
        banner.innerHTML = `
            <div><i class="bi bi-eye-fill me-2"></i><strong>Viewing:</strong> Journal Voucher #${voucherNumber} (read-only) &nbsp;|&nbsp; Data Period: <strong>${dataPeriodLabel()}</strong></div>
            <div class="d-flex gap-2">
                <a href="javascript:history.back()" class="btn btn-sm btn-outline-secondary">
                    <i class="bi bi-arrow-left me-1"></i>Back to Statement
                </a>
                <button type="button" class="btn btn-sm btn-warning" id="btnEnableEdit">
                    <i class="bi bi-pencil-square me-1"></i>Edit Voucher
                </button>
            </div>`;
        footer.parentNode.insertBefore(banner, footer);
        document.getElementById('btnSave').classList.add('d-none');
        document.getElementById('btnValidate').classList.add('d-none');
        document.getElementById('btnAddDebit').classList.add('d-none');
        document.getElementById('btnAddCredit').classList.add('d-none');
        const btnEnableEdit = document.getElementById('btnEnableEdit');
        btnEnableEdit.addEventListener('click', function () {
            banner.className = 'alert alert-warning d-flex align-items-center justify-content-between mb-0 py-2 px-3 rounded-0 border-0 border-bottom';
            banner.innerHTML = `
                <div><i class="bi bi-pencil-square me-2"></i><strong>Editing:</strong> Journal Voucher #${voucherNumber} &nbsp;|&nbsp; Data Period: <strong>${dataPeriodLabel()}</strong> (read-only)</div>
                <a href="javascript:location.reload()" class="btn btn-sm btn-outline-secondary"><i class="bi bi-x-circle me-1"></i>Cancel</a>`;
            document.getElementById('btnSave').classList.remove('d-none');
            document.getElementById('btnValidate').classList.remove('d-none');
            document.getElementById('btnAddDebit').classList.remove('d-none');
            document.getElementById('btnAddCredit').classList.remove('d-none');
        });
    }

    function resetForm() {
        document.getElementById('txtMasterNarration').value = '';
        lineItems = [];
        rowIdCounter = 0;
        renderLineItemsTable();
        VoucherCommon.displayValidationErrors([], 'validationAlertContainer');
    }
})();
