/**
 * voucherBank.js
 * Interactivity and controller for Bank Voucher Entry screen.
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
    let editBlocked = false;    // transaction type of the opened voucher is not supported on this screen

    let partyByAc = {};  

    async function loadPartyMap() {
        try {
            const r = await fetch('/Sales/Master/Party/GetAll?_=' + Date.now(), { cache: 'no-store' });
            if (!r.ok) return;   
            const j = await r.json();
            (Array.isArray(j) ? j : (j.result || [])).forEach(p => {
                const k = String(p.pAcCode || '').trim().toUpperCase();
                if (k) partyByAc[k] = p.pCode;
            });
        } catch (e) { console.error('Party map error:', e); }
    }

    function partyCodeBadge(accountCode) {
        const code = partyByAc[String(accountCode || '').trim().toUpperCase()];
        return code
            ? ' <span class="badge bg-info-subtle text-dark border border-info-subtle">Party Code: ' + code + '</span>'
            : '';
    }

    document.addEventListener('DOMContentLoaded', async function () {
        await initControlSettings();
        await loadBankAccounts();
        await VoucherCommon.loadPartyMap();  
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

    async function loadBankAccounts() {
        try {
            const resp = await fetch(`${BASE}/GetBankAccounts`);
            const banks = await resp.json();
            const sel = document.getElementById('selBankAccount');
            if (!sel) return;
            sel.innerHTML = '<option value="">-- Select Bank Account --</option>';
            banks.forEach(b => {
                const opt = document.createElement('option');
                opt.value = b.accountCode;
                opt.dataset.bankCode = b.bankCode;
                opt.textContent = `${b.bankName} [${b.accountCode}]`;
                sel.appendChild(opt);
            });
        } catch (e) { console.error('Error loading bank accounts:', e); }
    }

    async function updateBankBalance() {
        const sel = document.getElementById('selBankAccount');
        if (!sel || !sel.value) return;
        try {
            const resp = await fetch(`${BASE}/GetAccountBalance?accountCode=${encodeURIComponent(sel.value)}`);
            const data = await resp.json();
            const badge = document.getElementById('bankBalBadge');
            if (badge) {
                badge.textContent = `Balance: ${VoucherCommon.formatCurrency(data.balance || 0)}`;
                badge.className = (data.balance || 0) >= 0
                    ? 'badge bg-primary-subtle text-primary border border-primary-subtle'
                    : 'badge bg-danger-subtle text-danger border border-danger-subtle';
            }
        } catch (e) { console.error('Error fetching bank balance:', e); }
    }

    async function loadNextVoucherNumber() {
        if (isEditing) return; // never change number of an existing voucher
        try {
            const dateVal = document.getElementById('txtVoucherDate').value;
            const resp = await fetch(`${BASE}/GetNextVoucherNumber?voucherType=B&date=${encodeURIComponent(dateVal)}`);
            const data = await resp.json();
            document.getElementById('txtVoucherNumber').value = data.nextNumber || '';
        } catch (e) { console.error('Error loading next voucher number:', e); }
    }

    function isSalesReceiptMode() {
        return document.getElementById('txReceipt')?.checked === true
            && document.getElementById('chkSalesReceipt')?.checked === true;
    }

    function applySalesReceiptUi() {
        const isReceipt = document.getElementById('txReceipt')?.checked === true;
        const allowed = isReceipt && !isEditing;   
        const wrap = document.getElementById('salesReceiptWrap');
        const chk = document.getElementById('chkSalesReceipt');
        if (wrap) wrap.classList.toggle('d-none', !allowed);
        if (!allowed && chk) chk.checked = false;
        const btnPr = document.getElementById('btnOpenSalesReceipt');
        if (btnPr) btnPr.classList.toggle('d-none', !(isReceipt && isEditing));
    }
    function autoCheckSalesReceipt() {
        const isReceipt = document.getElementById('txReceipt')?.checked === true;
        const chk = document.getElementById('chkSalesReceipt');
        if (chk && isReceipt && !isEditing) chk.checked = true;
    }
    function setupEvents() {
        const sel = document.getElementById('selBankAccount');
        if (sel) {
            sel.addEventListener('change', async function () {
                document.getElementById('hidBankAccountCode').value = this.value;
                const selectedOpt = this.options[this.selectedIndex];
                document.getElementById('hidBankCode').value = selectedOpt ? (selectedOpt.dataset.bankCode || '') : '';
                await updateBankBalance();
                // Auto-fetch party cheque name from bank payment detail lines
                if (document.getElementById('txPayment').checked && lineItems.length > 0) {
                    const firstItem = lineItems[0];
                    if (firstItem && firstItem.accountCode) {
                        const cResp = await fetch(`${BASE}/GetPartyChequeName?accountCode=${encodeURIComponent(firstItem.accountCode)}`);
                        const cData = await cResp.json();
                        if (cData.chequeName) {
                            const chequeNameField = document.getElementById('txtChequeName');
                            if (chequeNameField && !chequeNameField.value) chequeNameField.value = cData.chequeName;
                        }
                    }
                }
            });
        }
        document.getElementById('txtVoucherDate').addEventListener('change', loadNextVoucherNumber);
        document.getElementById('btnAddRow').addEventListener('click', openAddNewItemModal);
        document.getElementById('btnValidate').addEventListener('click', handleValidate);
        document.getElementById('btnSave').addEventListener('click', handleSave);
        document.getElementById('btnClear').addEventListener('click', resetForm);
        //document.querySelectorAll('input[name="btnTxType"]').forEach(r => r.addEventListener('change', applySalesReceiptUi));
        document.querySelectorAll('input[name="btnTxType"]').forEach(r => r.addEventListener('change', function () {
            applySalesReceiptUi();
            autoCheckSalesReceipt();
        }));
        document.getElementById('chkSalesReceipt').addEventListener('change', async function () {
            if (isEditing) { this.checked = false; return; }   
            if (lineItems.length > 0) {
                const ok = await Swal.fire({
                    icon: 'warning',
                    title: 'Rows Remove',
                    text: 'Continue',
                    showCancelButton: true,
                    confirmButtonText: 'Yes, Reset',
                    cancelButtonText: 'No'
                });
                if (!ok.isConfirmed) { this.checked = !this.checked; return; }
                lineItems = [];
                rowIdCounter = 0;
                renderLineItemsTable();
            }
            applySalesReceiptUi();
        });

        applySalesReceiptUi();

    }
    function openAddNewItemModal() {
        VoucherCommon.openDetailEntryModal({
            isJournal: false,
            rowNumber: lineItems.length + 1,
            item: null,
            salesPartyOnly: isSalesReceiptMode(),
            defaultDbCr: document.querySelector('input[name="btnTxType"]:checked')?.value === '21' ? 'C' : 'D',
            onApply: async (newItem) => {
                rowIdCounter++;
                newItem.id = rowIdCounter;
                lineItems.push(newItem);
                renderLineItemsTable();
                VoucherCommon.showToast(
                    'Item Added',
                    `Line item #${lineItems.length} added successfully.`,
                    true
                );

                // Existing Bank Payment bill tagging and TDS logic unchanged
                const isPayment = document.getElementById('txPayment')?.checked;
                if (isPayment && newItem.tag !== 1) {
                    await promptBillTagging(newItem);
                    await checkAndApplyTds(newItem);
                }
            }
        });
    }

    async function promptBillTagging(item) {
        if (!item.accountCode || !item.amount) return false;
        const tagResult = await Swal.fire({
            title: 'Tag with Previous Bill?',
            text: `Tag this payment for ${item.accountName || item.accountCode} against an outstanding bill?`,
            icon: 'question',
            showCancelButton: true,
            confirmButtonText: 'Yes, Tag Bill',
            cancelButtonText: 'No (Advance)'
        });
        if (!tagResult.isConfirmed) return false;

        try {
            const vchNum = parseInt(document.getElementById('txtVoucherNumber')?.value) || null;
            const vchType = isEditing ? loadedVoucherType : 'B';
            const resp = await fetch(
                `${BASE}/GetOutstandingBills?accountCode=${encodeURIComponent(item.accountCode)}&voucherType=${encodeURIComponent(vchType)}&voucherNumber=${vchNum || ''}`
            );
            if (!resp.ok) throw new Error('Failed to fetch bills');
            const bills = await resp.json();

            if (!bills || bills.length === 0) {
                await Swal.fire(
                    {
                        icon: 'info',
                        title: 'No Outstanding Bills',
                        text: 'No unpaid bills found for this party.'
                    });
                return false;
            }

            return await showBillPickerModal(item, bills);
        }
        catch (e)
        {
            console.error('Bill tagging error:', e);
            return false;
        }
    }

    async function showBillPickerModal(item, bills) {
        const rows = bills.map((b, i) => {
            const dt = b.voucherDate ? b.voucherDate.substring(0, 10) : '-';
            const billRef = b.billNo ? `${b.billNo}${b.billDate ? ' / ' + b.billDate.substring(0, 10) : ''}` : '-';
            return `<tr class="bill-row" data-idx="${i}" style="cursor:pointer">
                <td>${b.voucherType}-${b.voucherNumber}/${b.serialNo}</td>
                <td>${dt}</td>
                <td>${billRef}</td>
                <td class="text-end">${VoucherCommon.formatCurrency(b.billAmount)}</td>
                <td class="text-end text-danger">${VoucherCommon.formatCurrency(b.paidAmount)}</td>
                <td class="text-end text-success fw-bold">${VoucherCommon.formatCurrency(b.balanceAmount)}</td>
            </tr>`;
        }).join('');

        const { value: selectedIdx } = await Swal.fire({
            title: `Outstanding Bills — ${item.accountName || item.accountCode}`,
            width: '860px',
            html: `
                <p class="text-muted small mb-2">Double-click or select a row and click <strong>Tag</strong>. Payment: <strong>${VoucherCommon.formatCurrency(item.amount)}</strong></p>
                <div style="max-height:340px;overflow-y:auto">
                <table class="table table-sm table-hover table-bordered mb-0 text-start" id="billPickerTable">
                    <thead class="table-dark"><tr>
                        <th>Voucher</th><th>Date</th><th>Bill No / Date</th>
                        <th class="text-end">Bill Amt</th><th class="text-end">Paid</th><th class="text-end">Balance</th>
                    </tr></thead>
                    <tbody>${rows}</tbody>
                </table></div>`,
                             showCancelButton: true,
                             confirmButtonText: 'Tag Selected',
                             cancelButtonText: 'Cancel',
                             didOpen: () => {
                let selIdx = null;
                document.querySelectorAll('#billPickerTable .bill-row').forEach(tr => {
                    tr.addEventListener('click', () => {
                        document.querySelectorAll('#billPickerTable .bill-row').forEach(r => r.classList.remove('table-warning'));
                        tr.classList.add('table-warning');
                        selIdx = parseInt(tr.dataset.idx);
                    });
                    tr.addEventListener('dblclick', () => {
                        selIdx = parseInt(tr.dataset.idx);
                        Swal.clickConfirm();
                    });
                });
                const confirmBtn = Swal.getConfirmButton();
                if (confirmBtn) {
                    confirmBtn.addEventListener('click', () => { Swal._selectedBillIdx = selIdx; });
                }
            },
            preConfirm: () => {
                return Swal._selectedBillIdx;
            }
        });

        if (selectedIdx == null || selectedIdx === undefined || selectedIdx < 0) return false;
        const bill = bills[selectedIdx];
        if (!bill) return false;

        if (bill.balanceAmount < item.amount) {
            await Swal.fire({
                icon: 'warning',
                title: 'Insufficient Balance',
                text: `Bill balance ₹${VoucherCommon.formatCurrency(bill.balanceAmount)} is less than payment ₹${VoucherCommon.formatCurrency(item.amount)}.`
            });
            return false;
        }

        // Tag the payment line with the bill reference
        item.billVchType = bill.voucherType;
        item.billVchNumber = bill.voucherNumber;
        item.billVchSrNo = bill.serialNo;
        item.billVchDataPeriod = bill.dataPeriod;
        // Also carry bill no / date for display and record
        if (bill.billNo && !item.billNo) item.billNo = bill.billNo;
        if (bill.billDate && !item.billDate) item.billDate = bill.billDate ? bill.billDate.substring(0, 10) : null;

        renderLineItemsTable();
        VoucherCommon.showToast('Bill Tagged', `Tagged to ${bill.voucherType}-${bill.voucherNumber}/${bill.serialNo}.`, true);
        return true;
    }

    async function checkAndApplyTds(item) {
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

            // Reduce original party line by TDS amount
            item.amount = item.amount - tdsAmount;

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
            tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-muted">
                <i class="bi bi-inbox fs-3 d-block mb-1"></i>
                No detail line items added yet. Click <strong><i class="bi bi-plus-circle"></i> Add Row</strong> to create an entry.</td></tr>`;
            recalculateTotal();
            return;
        }

        lineItems.forEach((item, index) => {
            const rowNumber = index + 1;
            const tr = document.createElement('tr');
            tr.dataset.id = item.id;

            let billHtml = '<span class="text-muted small">-</span>';
            if (item.billVchType) {
                billHtml = `<span class="badge bg-success-subtle text-success border border-success-subtle"><i class="bi bi-link-45deg"></i> ${item.billVchType}-${item.billVchNumber}/${item.billVchSrNo}</span>`;
                if (item.billNo) billHtml += `<br><small class="font-monospace">Bill: ${item.billNo}</small>`;
            } else if (item.billNo) {
                billHtml = `<span class="badge bg-light text-dark border font-monospace">Bill: ${item.billNo}</span>`;
                if (item.billDate) billHtml += `<br><small class="text-muted">Dt: ${item.billDate}</small>`;
                if (item.dueDate) billHtml += `<br><span class="badge bg-warning-subtle text-dark border mt-1">Due: ${item.dueDate}</span>`;
            }

            let ccHtml = '<span class="text-muted small">-</span>';
            if (item.costCentreCode) {
                ccHtml = `<span class="badge bg-info-subtle text-dark border border-info-subtle d-inline-block text-start" style="max-width:100%;white-space:normal;color:#212529 !important;font-weight:600;" data-bs-toggle="tooltip" data-bs-placement="top" title="${item.costCentreName || item.costCentreCode}"><i class="bi bi-diagram-3 me-1"></i>${item.costCentreName || item.costCentreCode}</span>`;
            } else if (item.requiresCostCentre) {
                ccHtml = `<span class="badge bg-danger-subtle text-danger border border-danger-subtle"><i class="bi bi-exclamation-circle me-1"></i>CC Required</span>`;
            }

            let narrHtml = '<span class="text-muted small">-</span>';
            if (item.narration1 || item.narration2 || item.narration3) {
                narrHtml = '<div class="small text-start">';
                if (item.narration1) narrHtml += `<div><strong>L1:</strong> ${item.narration1}</div>`;
                if (item.narration2) narrHtml += `<div class="text-muted"><strong>L2:</strong> ${item.narration2}</div>`;
                if (item.narration3) narrHtml += `<div class="text-muted"><strong>L3:</strong> ${item.narration3}</div>`;
                narrHtml += '</div>';
            }

            tr.innerHTML = `
                <td class="text-center fw-bold text-muted">${rowNumber}</td>
                <td>
                    <div class="fw-semibold text-dark">${item.accountName || '<span class="text-danger">Select Account</span>'}</div>
                   <div class="small font-monospace text-muted">GL: [${item.accountCode || '----'}]${VoucherCommon.partyCodeBadge(item.accountCode)}</div>
                </td>
                <td class="text-end fw-bold font-monospace fs-6 text-primary">${VoucherCommon.formatCurrency(item.amount)}</td>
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
                    isJournal: false,
                    rowNumber,
                    item,
                    salesPartyOnly: isSalesReceiptMode(),
                    // NEW: Same filter when editing an existing line
                   // salesPartyOnly:document.querySelector('input[name="btnTxType"]:checked')?.value === '21',

                    onApply: (updated) => {
                        Object.assign(item, updated);
                        renderLineItemsTable();
                        VoucherCommon.showToast(
                            'Updated',
                            `Line item #${rowNumber} updated.`,
                            true
                        );
                    }
                });
            });


            tr.querySelector('.btn-remove-row').addEventListener('click', () => removeLineItem(item.id));
            tbody.appendChild(tr);
            if (window.bootstrap) tr.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => new bootstrap.Tooltip(el));
        });
        recalculateTotal();
    }

    function recalculateTotal() {
        const total = lineItems.reduce((acc, curr) => acc + (parseFloat(curr.amount) || 0), 0);
        document.getElementById('lblTotalAmount').textContent = VoucherCommon.formatCurrency(total);
    }

    function buildSubmissionPayload() {
        const txType = parseInt(document.querySelector('input[name="btnTxType"]:checked').value, 10);
        const voucherDate = document.getElementById('txtVoucherDate').value;
        const bankAccountCode = document.getElementById('selBankAccount').value;
        const bankCode = parseInt(document.getElementById('hidBankCode').value, 10) || null;
        const chequeNo = document.getElementById('txtChequeNo').value.trim();
        const chequeDate = document.getElementById('txtChequeDate').value;
        const chequeName = document.getElementById('txtChequeName').value.trim();

        const masterNarr = document.getElementById('txtMasterNarration').value.trim();
        const vchNumber = parseInt(document.getElementById('txtVoucherNumber').value, 10) || 0;

        return {
            nature: 1,
            voucherType: isEditing ? loadedVoucherType : 'B',
            voucherNumber: vchNumber,
            voucherDate,
            isEdit: isEditing,
            dataPeriod: loadedDataPeriod,
            transactionType: txType,
            cashBankCode: bankAccountCode,
            bankCode,
            chequeNo: chequeNo || null,
            chequeDate: chequeDate || null,
            chequeName: chequeName || null,
            masterNarration: masterNarr,
            lineItems: lineItems.map((item, index) => ({
                serialNo: index + 1,
                accountCode: item.accountCode,
                accountName: item.accountName,
                debitCredit: item.debitCredit || (txType === 20 ? 'D' : 'C'),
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
                tag: item.tag ?? null,
                billVchType: item.billVchType || null,
                billVchNumber: item.billVchNumber || null,
                billVchSrNo: item.billVchSrNo || null,
                billVchDataPeriod: item.billVchDataPeriod || null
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
                VoucherCommon.showToast('Validation Success', 'All voucher entries and business rules passed cleanly!', true);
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
        const perms = window.VoucherPerms || { canAdd: true, canEdit: true };
        if ((isEditing && !perms.canEdit) || (!isEditing && !perms.canAdd)) {
            VoucherCommon.showToast('Not allowed', 'You do not have permission to save this voucher.', false);
            return;
        }
        if (editBlocked) {
            VoucherCommon.showToast('Not supported', 'This voucher\'s transaction type cannot be edited on this screen.', false);
            return;
        }
        if (lineItems.length === 0) {
            VoucherCommon.showToast('Incomplete', 'Please add at least one line item before saving.', false);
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

                // NEW: Bank Receipt just created -> open it so "Generate Payment Receipt" is enabled
                if (payload.transactionType === 21) {
                    const vchNo = result.voucherNumber || payload.voucherNumber;
                    const dp = result.dataPeriod || '';
                    setTimeout(() => {
                        window.location.href = window.location.pathname
                            + '?voucherType=' + encodeURIComponent(payload.voucherType)
                            + '&voucherNumber=' + vchNo
                            + (dp ? '&dataPeriod=' + encodeURIComponent(dp) : '');
                    }, 800);
                    return;
                }

                resetForm();
                await loadNextVoucherNumber();
                await updateBankBalance();
            }

            else {
                VoucherCommon.displayValidationErrors(result.errors || [{ message: result.message }], 'validationAlertContainer');
                VoucherCommon.showToast('Save Error', result.message || 'Failed to save voucher.', false);
            }
        } catch (e) {
            console.error('Save error:', e);
            VoucherCommon.showToast('Error', 'Network or server error: ' + e.message, false);
        } finally {
            saveBtn.disabled = false;
            saveBtn.innerHTML = '<i class="bi bi-save2-fill"></i> Save Bank Voucher';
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
            isEditing = true;

            document.getElementById('txtVoucherDate').value = v.voucherDate ? v.voucherDate.substring(0, 10) : '';
            document.getElementById('txtVoucherNumber').value = v.voucherNumber || '';
            document.getElementById('txtMasterNarration').value = v.masterNarration || '';
            document.getElementById('txtChequeNo').value = v.chequeNo || '';
            document.getElementById('txtChequeDate').value = v.chequeDate ? v.chequeDate.substring(0, 10) : '';
            document.getElementById('txtChequeName').value = v.chequeName || '';

            const sel = document.getElementById('selBankAccount');
            if (sel && v.cashBankCode) {
                let found = false;
                for (const opt of sel.options) { if (opt.value === v.cashBankCode) { opt.selected = true; found = true; break; } }
                if (!found) { sel.add(new Option(v.cashBankCode, v.cashBankCode, true, true)); }
                document.getElementById('hidBankAccountCode').value = v.cashBankCode;
            }
            await updateBankBalance();

            const txType = v.transactionType || 20;
            const radio = document.querySelector(`input[name="btnTxType"][value="${txType}"]`);
            if (radio) { radio.checked = true; }
            else { editBlocked = true; VoucherCommon.showToast('Not supported', `Transaction type ${txType} cannot be edited on this screen.`, false); }
            // Bank Receipt: show the Sales Payment Receipt button (v.salesReceipt is set once it has been generated)
            // Bank Receipt: show the Generate Payment Receipt button with voucher data
            if (txType === 21) {
                const selOpt = sel && sel.selectedOptions[0];

                BankSalesReceipt.init({
                    dataPeriod: v.dataPeriod,
                    voucherType: (v.voucherType || voucherType).trim(),
                    voucherNumber: v.voucherNumber,
                    cashBankCode: v.cashBankCode,
                    bankCode: selOpt && selOpt.dataset.bankCode ? parseInt(selOpt.dataset.bankCode, 10) : null,
                    chequeNo: v.chequeNo || null,
                    chequeDate: v.chequeDate ? v.chequeDate.substring(0, 10) : null,
                    lines: (v.lineItems || [])
                        .filter(i => i.accountCode !== v.cashBankCode && i.debitCredit === 'C')
                        .map((i, idx) => ({
                            accountCode: i.accountCode,
                            accountName: i.accountName,
                            amount: i.amount,
                            serialNumber: i.serialNo ?? (idx + 1)
                        }))
                });
            }
            lineItems = [];
            rowIdCounter = 0;
            (v.lineItems || []).forEach(item => {
                if (item.accountCode === v.cashBankCode) return;
                rowIdCounter++;
                lineItems.push({
                    id: rowIdCounter,
                    accountCode: item.accountCode, accountName: item.accountName,
                    amount: item.amount, debitCredit: item.debitCredit,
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
                    quantity: item.quantity, tag: item.tag,
                    billVchType: item.billVchType || null,
                    billVchNumber: item.billVchNumber || null,
                    billVchSrNo: item.billVchSrNo || null,
                    billVchDataPeriod: item.billVchDataPeriod || null
                });
            });
            applySalesReceiptUi();
            renderLineItemsTable();
            setViewMode(voucherType, voucherNumber);
            const btnEdit = document.getElementById('btnEnableEdit');
            if (isEditMode && btnEdit) btnEdit.click();
            VoucherCommon.showToast('Voucher Loaded', `Bank Voucher #${voucherNumber} loaded for review.`, true);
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
        const canEdit = (window.VoucherPerms || { canEdit: true }).canEdit;
        const footer = document.querySelector('.card-footer');
        if (!footer) return;
        const banner = document.createElement('div');
        banner.className = 'alert alert-info d-flex align-items-center justify-content-between mb-0 py-2 px-3 rounded-0 border-0 border-bottom';
        banner.innerHTML = `
            <div><i class="bi bi-eye-fill me-2"></i><strong>Viewing:</strong> Bank Voucher #${voucherNumber} (read-only) &nbsp;|&nbsp; Data Period: <strong>${dataPeriodLabel()}</strong></div>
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
        const btnEnableEdit = document.getElementById('btnEnableEdit');
        if (btnEnableEdit) btnEnableEdit.addEventListener('click', function ()
        {
            banner.className = 'alert alert-warning d-flex align-items-center justify-content-between mb-0 py-2 px-3 rounded-0 border-0 border-bottom';
            banner.innerHTML = `
                <div><i class="bi bi-pencil-square me-2"></i><strong>Editing:</strong> Bank Voucher #${voucherNumber} &nbsp;|&nbsp; Data Period: <strong>${dataPeriodLabel()}</strong> (read-only)</div>
                <a href="javascript:location.reload()" class="btn btn-sm btn-outline-secondary"><i class="bi bi-x-circle me-1"></i>Cancel</a>`;
            document.getElementById('btnSave').classList.remove('d-none');
            document.getElementById('btnValidate').classList.remove('d-none');
        });
    }

    function resetForm() {
        document.getElementById('txtMasterNarration').value = '';
        document.getElementById('txtChequeNo').value = '';
        document.getElementById('txtChequeDate').value = '';
        document.getElementById('txtChequeName').value = '';
        lineItems = [];
        rowIdCounter = 0;
        renderLineItemsTable();
        VoucherCommon.displayValidationErrors([], 'validationAlertContainer');

        const chkS = document.getElementById('chkSalesReceipt');
        if (chkS) chkS.checked = false;
        applySalesReceiptUi();
        autoCheckSalesReceipt();
    }
})();
