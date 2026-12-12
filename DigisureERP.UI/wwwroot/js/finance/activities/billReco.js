/**
 * Bill Reconciliation (Tag Debtors / Creditors) — DigisureERP
 * Routes: /Finance/Activities/BillReco/*  -> proxy -> api/Finance/Activities/BillReco/*
 */

(function () {
    'use strict';

    const BASE = '/Finance/Activities/BillReco';

    const state = {
        account: null,
        debitEntries: [],
        creditEntries: [],
        selectedDebitIndex: -1,
        selectedCreditIndex: -1,
        activeView: 'both'
    };

    document.addEventListener('DOMContentLoaded', function () {
        setupEventListeners();
        setupAccountSearch();

        const initialCode = document.getElementById('txtAccountCode').value.trim();
        if (initialCode) fetchAccountAndLoad(initialCode);
    });

    function setupEventListeners() {
        document.getElementById('btnShow').addEventListener('click', function () {
            const code = document.getElementById('txtAccountCode').value.trim();
            if (!code) { showToast('Please enter or select an Account Code first.', 'warning'); return; }
            loadData(code);
        });

        document.getElementById('txtAccountCode').addEventListener('keydown', function (e) {
            if (e.key === 'Enter') { e.preventDefault(); const code = this.value.trim(); if (code) fetchAccountAndLoad(code); }
            else if (e.key === 'F5') { e.preventDefault(); openAccountModal(); }
        });

        window.addEventListener('keydown', function (e) {
            if (e.key === 'F5' && !e.ctrlKey) { e.preventDefault(); openAccountModal(); }
        });

        document.getElementById('btnBrowseAccount').addEventListener('click', openAccountModal);

        document.querySelectorAll('input[name="optViewGrid"]').forEach(radio => {
            radio.addEventListener('change', function () { state.activeView = this.value; applyViewMode(); });
        });

        document.getElementById('btnTagSelected').addEventListener('click', handleTagSelected);
        document.getElementById('btnTagCustom').addEventListener('click', handleOpenCustomTagModal);
        document.getElementById('btnConfirmCustomTag').addEventListener('click', handleConfirmCustomTag);
        document.getElementById('btnTagOpening').addEventListener('click', handleTagOpening);
        document.getElementById('btnUntagSelected').addEventListener('click', handleUntagSelected);
        document.getElementById('btnUntagAll').addEventListener('click', function () {
            new bootstrap.Modal(document.getElementById('modalUntagAllConfirm')).show();
        });
        document.getElementById('btnConfirmUntagAll').addEventListener('click', handleConfirmUntagAll);
        document.getElementById('btnAutoTagFifo').addEventListener('click', handleAutoTagFifo);

        document.getElementById('chkOnlyBalance').addEventListener('change', function () {
            if (state.account?.accountCode) loadData(state.account.accountCode);
        });
    }

    function applyViewMode() {
        const pDebit = document.getElementById('panelDebit');
        const pCredit = document.getElementById('panelCredit');
        if (state.activeView === 'both') {
            pDebit.classList.remove('d-none', 'col-xl-12'); pDebit.classList.add('col-xl-6');
            pCredit.classList.remove('d-none', 'col-xl-12'); pCredit.classList.add('col-xl-6');
        } else if (state.activeView === 'debit') {
            pDebit.classList.remove('d-none', 'col-xl-6'); pDebit.classList.add('col-xl-12');
            pCredit.classList.add('d-none');
        } else {
            pCredit.classList.remove('d-none', 'col-xl-6'); pCredit.classList.add('col-xl-12');
            pDebit.classList.add('d-none');
        }
    }

    async function fetchAccountAndLoad(code) {
        try {
            const fromDate = document.getElementById('txtFromDate').value;
            const toDate = document.getElementById('txtToDate').value;
            const response = await fetch(`${BASE}/GetData?accountCode=${encodeURIComponent(code)}&fromDate=${fromDate}&toDate=${toDate}`);
            const result = await response.json();
            if (result.success && result.account) {
                document.getElementById('txtAccountName').value = result.account.accountName;
                populateData(result);
            } else {
                showToast(result.message || 'Account not found', 'danger');
            }
        } catch (err) {
            showToast('Error querying account: ' + err.message, 'danger');
        }
    }

    async function loadData(code) {
        const fromDate = document.getElementById('txtFromDate').value;
        const toDate = document.getElementById('txtToDate').value;
        const onlyBalance = document.getElementById('chkOnlyBalance').checked;
        const refFilter = document.getElementById('txtRefFilter').value.trim();
        const amountFilter = document.getElementById('txtAmountFilter').value.trim();

        setLoadingState(true);
        try {
            let url = `${BASE}/GetData?accountCode=${encodeURIComponent(code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&onlyBalance=${onlyBalance}`;
            if (refFilter) url += `&refFilter=${encodeURIComponent(refFilter)}`;
            if (amountFilter) url += `&amountFilter=${encodeURIComponent(amountFilter)}`;

            const response = await fetch(url);
            const result = await response.json();
            if (!result.success) { showToast(result.message || 'Failed to load data', 'danger'); return; }
            populateData(result);
        } catch (err) {
            showToast('Network error: ' + err.message, 'danger');
        } finally {
            setLoadingState(false);
        }
    }

    function populateData(result) {
        state.account = result.account;
        state.debitEntries = result.debitEntries || [];
        state.creditEntries = result.creditEntries || [];
        state.selectedDebitIndex = -1;
        state.selectedCreditIndex = -1;

        const badgeAccount = document.getElementById('badgeAccountHeader');
        badgeAccount.className = 'badge bg-primary text-white border px-3 py-2 fs-6';
        badgeAccount.innerHTML = `<i class="bi bi-person-check me-1"></i> ${state.account.accountCode} : ${state.account.accountName}`;

        const badgeOpening = document.getElementById('badgeOpeningBal');
        const badgeAvail = document.getElementById('badgeRemainingOpening');

        if (state.account.openingBalance > 0) {
            badgeOpening.classList.remove('d-none');
            document.getElementById('lblOpeningAmt').innerText = `₹${formatMoney(state.account.openingBalance)} ${state.account.drCrText}`;
            badgeAvail.classList.remove('d-none');
            document.getElementById('lblAvailOpeningAmt').innerText = `₹${formatMoney(state.account.remainingOpening)} ${state.account.drCrText}`;
        } else {
            badgeOpening.classList.add('d-none');
            badgeAvail.classList.add('d-none');
        }

        document.getElementById('badgeDebitCount').innerText = result.summary.totalDebitCount;
        document.getElementById('lblDebitTotal').innerText = `₹${formatMoney(result.summary.totalDebitAmount)}`;
        document.getElementById('lblDebitBalance').innerText = `₹${formatMoney(result.summary.totalDebitBalance)}`;
        document.getElementById('badgeCreditCount').innerText = result.summary.totalCreditCount;
        document.getElementById('lblCreditTotal').innerText = `₹${formatMoney(result.summary.totalCreditAmount)}`;
        document.getElementById('lblCreditBalance').innerText = `₹${formatMoney(result.summary.totalCreditBalance)}`;

        renderDebitTable();
        renderCreditTable();
        updateActionButtons();
    }

    function renderDebitTable() {
        const tbody = document.getElementById('tbodyDebits');
        tbody.innerHTML = '';
        if (state.debitEntries.length === 0) {
            tbody.innerHTML = `<tr><td colspan="9" class="text-center py-4 text-muted"><i class="bi bi-check2-circle text-success fs-3 d-block mb-1"></i>No open debit entries found for this period.</td></tr>`;
            return;
        }
        state.debitEntries.forEach((item, idx) => {
            const tr = document.createElement('tr');
            tr.style.cursor = 'pointer';
            tr.id = `dr-row-${idx}`;
            if (state.selectedDebitIndex === idx) tr.classList.add('table-primary');
            const vchDateStr = item.vdDate ? formatDate(item.vdDate) : '-';
            const refStr = item.vdRefNo ? `${item.vdRefNo}${item.vdRefDate ? ' (' + formatDate(item.vdRefDate) + ')' : ''}` : '-';
            const chqStr = item.vdChqNo ? `${item.vdChqNo}${item.vdChqDate ? ' (' + formatDate(item.vdChqDate) + ')' : ''}` : '-';
            tr.innerHTML = `
                <td class="text-center"><input type="radio" name="radDebit" id="radDr_${idx}" ${state.selectedDebitIndex === idx ? 'checked' : ''} /></td>
                <td><span class="badge bg-light text-dark border me-1">${item.vdType}</span><strong>${item.vdNumber}</strong><span class="text-muted small">/${item.vdSrNo}</span></td>
                <td class="text-nowrap small">${vchDateStr}</td>
                <td class="small text-truncate" style="max-width:130px;" title="${refStr}">${refStr}</td>
                <td class="small text-truncate" style="max-width:120px;" title="${chqStr}">${chqStr}</td>
                <td class="text-end small">₹${formatMoney(item.vdAmount)}</td>
                <td class="text-end small text-muted">₹${formatMoney(item.tagAmount)}</td>
                <td class="text-end fw-bold text-primary">₹${formatMoney(item.balanceAmount)}</td>
                <td class="text-center">${statusBadge(item)}</td>`;
            tr.addEventListener('click', () => selectDebitRow(idx));
            tbody.appendChild(tr);
        });
    }

    function renderCreditTable() {
        const tbody = document.getElementById('tbodyCredits');
        tbody.innerHTML = '';
        if (state.creditEntries.length === 0) {
            tbody.innerHTML = `<tr><td colspan="9" class="text-center py-4 text-muted"><i class="bi bi-check2-circle text-success fs-3 d-block mb-1"></i>No open credit entries found for this period.</td></tr>`;
            return;
        }
        state.creditEntries.forEach((item, idx) => {
            const tr = document.createElement('tr');
            tr.style.cursor = 'pointer';
            tr.id = `cr-row-${idx}`;
            if (state.selectedCreditIndex === idx) tr.classList.add('table-success');
            const vchDateStr = item.vdDate ? formatDate(item.vdDate) : '-';
            const refStr = item.vdRefNo ? `${item.vdRefNo}${item.vdRefDate ? ' (' + formatDate(item.vdRefDate) + ')' : ''}` : '-';
            const chqStr = item.vdChqNo ? `${item.vdChqNo}${item.vdChqDate ? ' (' + formatDate(item.vdChqDate) + ')' : ''}` : '-';
            tr.innerHTML = `
                <td class="text-center"><input type="radio" name="radCredit" id="radCr_${idx}" ${state.selectedCreditIndex === idx ? 'checked' : ''} /></td>
                <td><span class="badge bg-light text-dark border me-1">${item.vdType}</span><strong>${item.vdNumber}</strong><span class="text-muted small">/${item.vdSrNo}</span></td>
                <td class="text-nowrap small">${vchDateStr}</td>
                <td class="small text-truncate" style="max-width:130px;" title="${refStr}">${refStr}</td>
                <td class="small text-truncate" style="max-width:120px;" title="${chqStr}">${chqStr}</td>
                <td class="text-end small">₹${formatMoney(item.vdAmount)}</td>
                <td class="text-end small text-muted">₹${formatMoney(item.tagAmount)}</td>
                <td class="text-end fw-bold text-success">₹${formatMoney(item.balanceAmount)}</td>
                <td class="text-center">${statusBadge(item)}</td>`;
            tr.addEventListener('click', () => selectCreditRow(idx));
            tbody.appendChild(tr);
        });
    }

    function statusBadge(item) {
        if (item.balanceAmount <= 0) return '<span class="badge bg-secondary-subtle text-secondary border">Closed</span>';
        if (item.tagAmount > 0) return '<span class="badge bg-warning-subtle text-warning-emphasis border">Partial</span>';
        return '<span class="badge bg-success-subtle text-success border">Open</span>';
    }

    function selectDebitRow(idx) {
        state.selectedDebitIndex = state.selectedDebitIndex === idx ? -1 : idx;
        state.debitEntries.forEach((_, i) => {
            const row = document.getElementById(`dr-row-${i}`);
            const rad = document.getElementById(`radDr_${i}`);
            if (row) { row.classList.toggle('table-primary', i === state.selectedDebitIndex); if (rad) rad.checked = i === state.selectedDebitIndex; }
        });
        updateActionButtons();
    }

    function selectCreditRow(idx) {
        state.selectedCreditIndex = state.selectedCreditIndex === idx ? -1 : idx;
        state.creditEntries.forEach((_, i) => {
            const row = document.getElementById(`cr-row-${i}`);
            const rad = document.getElementById(`radCr_${i}`);
            if (row) { row.classList.toggle('table-success', i === state.selectedCreditIndex); if (rad) rad.checked = i === state.selectedCreditIndex; }
        });
        updateActionButtons();
    }

    function updateActionButtons() {
        const drSelected = state.selectedDebitIndex >= 0 ? state.debitEntries[state.selectedDebitIndex] : null;
        const crSelected = state.selectedCreditIndex >= 0 ? state.creditEntries[state.selectedCreditIndex] : null;
        const hasData = state.debitEntries.length > 0 || state.creditEntries.length > 0;

        document.getElementById('btnAutoTagFifo').disabled = !(state.debitEntries.length > 0 && state.creditEntries.length > 0);
        document.getElementById('btnUntagAll').disabled = !hasData;

        const btnTagSelected = document.getElementById('btnTagSelected');
        const btnTagCustom = document.getElementById('btnTagCustom');
        const summarySpan = document.getElementById('selectionSummary');

        if (drSelected && crSelected) {
            const matchAmt = Math.min(drSelected.balanceAmount, crSelected.balanceAmount);
            btnTagSelected.disabled = matchAmt <= 0;
            btnTagSelected.innerHTML = `<i class="bi bi-link-45deg me-1"></i> Tag Selected (₹${formatMoney(matchAmt)})`;
            btnTagCustom.disabled = matchAmt <= 0;
            summarySpan.innerHTML = `<span class="badge bg-success-subtle text-success-emphasis border px-2 py-1"><i class="bi bi-check-circle me-1"></i> Selected: Dr #${drSelected.vdNumber} (Bal: ₹${formatMoney(drSelected.balanceAmount)}) &amp; Cr #${crSelected.vdNumber} (Bal: ₹${formatMoney(crSelected.balanceAmount)}) &rarr; Adjust <strong>₹${formatMoney(matchAmt)}</strong></span>`;
        } else {
            btnTagSelected.disabled = true;
            btnTagSelected.innerHTML = `<i class="bi bi-link-45deg me-1"></i> Tag Selected`;
            btnTagCustom.disabled = true;
            if (drSelected) summarySpan.innerHTML = `<span class="badge bg-primary-subtle text-primary border px-2 py-1">Selected Debit #${drSelected.vdNumber} (Bal: ₹${formatMoney(drSelected.balanceAmount)})</span>`;
            else if (crSelected) summarySpan.innerHTML = `<span class="badge bg-success-subtle text-success border px-2 py-1">Selected Credit #${crSelected.vdNumber} (Bal: ₹${formatMoney(crSelected.balanceAmount)})</span>`;
            else summarySpan.innerHTML = `<span class="badge bg-light text-dark border"><i class="bi bi-info-circle me-1 text-primary"></i> Select 1 Debit and 1 Credit row to tag</span>`;
        }

        const btnTagOpening = document.getElementById('btnTagOpening');
        btnTagOpening.disabled = true;
        if (state.account && state.account.remainingOpening > 0) {
            if (state.account.isCredit && drSelected && drSelected.balanceAmount > 0) {
                const opMatch = Math.min(state.account.remainingOpening, drSelected.balanceAmount);
                btnTagOpening.disabled = false;
                btnTagOpening.innerHTML = `<i class="bi bi-box-arrow-in-down me-1"></i> Tag Opening (₹${formatMoney(opMatch)})`;
            } else if (!state.account.isCredit && crSelected && crSelected.balanceAmount > 0) {
                const opMatch = Math.min(state.account.remainingOpening, crSelected.balanceAmount);
                btnTagOpening.disabled = false;
                btnTagOpening.innerHTML = `<i class="bi bi-box-arrow-in-down me-1"></i> Tag Opening (₹${formatMoney(opMatch)})`;
            } else {
                btnTagOpening.innerHTML = `<i class="bi bi-box-arrow-in-down me-1"></i> Tag Against Opening`;
            }
        } else {
            btnTagOpening.innerHTML = `<i class="bi bi-box-arrow-in-down me-1"></i> Tag Against Opening`;
        }

        const canUntagDr = drSelected && drSelected.tagAmount > 0;
        const canUntagCr = crSelected && crSelected.tagAmount > 0;
        document.getElementById('btnUntagSelected').disabled = !(canUntagDr || canUntagCr);
    }

    async function postJson(path, payload) {
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
        const headers = { 'Content-Type': 'application/json' };
        if (token) headers['RequestVerificationToken'] = token;
        return fetch(`${BASE}/${path}`, { method: 'POST', headers, body: JSON.stringify(payload) });
    }

    async function handleTagSelected() {
        const dr = state.debitEntries[state.selectedDebitIndex];
        const cr = state.creditEntries[state.selectedCreditIndex];
        if (!dr || !cr) return;
        const payload = {
            debitVoucher: { dataPeriod: dr.vdDataPeriod, type: dr.vdType, number: dr.vdNumber, srNo: dr.vdSrNo },
            creditVoucher: { dataPeriod: cr.vdDataPeriod, type: cr.vdType, number: cr.vdNumber, srNo: cr.vdSrNo },
            tagAmount: null
        };
        setLoadingState(true);
        try {
            const result = await (await postJson('Tag', payload)).json();
            if (result.success) { showToast(result.message, 'success'); loadData(state.account.accountCode); }
            else showToast(result.message, 'danger');
        } catch (err) { showToast('Error tagging: ' + err.message, 'danger'); }
        finally { setLoadingState(false); }
    }

    function handleOpenCustomTagModal() {
        const dr = state.debitEntries[state.selectedDebitIndex];
        const cr = state.creditEntries[state.selectedCreditIndex];
        if (!dr || !cr) return;
        const maxAmt = Math.min(dr.balanceAmount, cr.balanceAmount);
        document.getElementById('txtCustomTagAmount').value = maxAmt.toFixed(2);
        document.getElementById('txtCustomTagAmount').max = maxAmt;
        document.getElementById('lblCustomTagMax').innerText = `Maximum allowed: ₹${formatMoney(maxAmt)}`;
        document.getElementById('lblCustomTagPrompt').innerText = `Adjust between Debit #${dr.vdNumber} and Credit #${cr.vdNumber}:`;
        new bootstrap.Modal(document.getElementById('modalCustomTag')).show();
    }

    async function handleConfirmCustomTag() {
        const dr = state.debitEntries[state.selectedDebitIndex];
        const cr = state.creditEntries[state.selectedCreditIndex];
        if (!dr || !cr) return;
        const customAmt = parseFloat(document.getElementById('txtCustomTagAmount').value);
        const maxAmt = Math.min(dr.balanceAmount, cr.balanceAmount);
        if (isNaN(customAmt) || customAmt <= 0) { showToast('Please enter a valid amount > 0', 'warning'); return; }
        if (customAmt > maxAmt) { showToast(`Amount cannot exceed ₹${formatMoney(maxAmt)}`, 'warning'); return; }
        const payload = {
            debitVoucher: { dataPeriod: dr.vdDataPeriod, type: dr.vdType, number: dr.vdNumber, srNo: dr.vdSrNo },
            creditVoucher: { dataPeriod: cr.vdDataPeriod, type: cr.vdType, number: cr.vdNumber, srNo: cr.vdSrNo },
            tagAmount: customAmt
        };
        bootstrap.Modal.getInstance(document.getElementById('modalCustomTag')).hide();
        setLoadingState(true);
        try {
            const result = await (await postJson('Tag', payload)).json();
            if (result.success) { showToast(result.message, 'success'); loadData(state.account.accountCode); }
            else showToast(result.message, 'danger');
        } catch (err) { showToast('Error tagging: ' + err.message, 'danger'); }
        finally { setLoadingState(false); }
    }

    async function handleTagOpening() {
        const dr = state.selectedDebitIndex >= 0 ? state.debitEntries[state.selectedDebitIndex] : null;
        const cr = state.selectedCreditIndex >= 0 ? state.creditEntries[state.selectedCreditIndex] : null;
        let targetVch = null, isDebit = false;
        if (state.account.isCredit && dr) { targetVch = dr; isDebit = true; }
        else if (!state.account.isCredit && cr) { targetVch = cr; isDebit = false; }
        if (!targetVch) { showToast('Please select a compatible voucher to tag against opening balance.', 'warning'); return; }
        const payload = {
            accountCode: state.account.accountCode,
            voucher: { dataPeriod: targetVch.vdDataPeriod, type: targetVch.vdType, number: targetVch.vdNumber, srNo: targetVch.vdSrNo },
            isDebit, tagAmount: null
        };
        setLoadingState(true);
        try {
            const result = await (await postJson('TagOpening', payload)).json();
            if (result.success) { showToast(result.message, 'success'); loadData(state.account.accountCode); }
            else showToast(result.message, 'danger');
        } catch (err) { showToast('Error tagging opening: ' + err.message, 'danger'); }
        finally { setLoadingState(false); }
    }

    async function handleUntagSelected() {
        const dr = state.selectedDebitIndex >= 0 ? state.debitEntries[state.selectedDebitIndex] : null;
        const cr = state.selectedCreditIndex >= 0 ? state.creditEntries[state.selectedCreditIndex] : null;
        const target = (dr && dr.tagAmount > 0) ? dr : (cr && cr.tagAmount > 0 ? cr : null);
        if (!target) { showToast('Please select a voucher with a tagged amount > 0 to untag.', 'warning'); return; }
        const payload = { voucher: { dataPeriod: target.vdDataPeriod, type: target.vdType, number: target.vdNumber, srNo: target.vdSrNo } };
        setLoadingState(true);
        try {
            const result = await (await postJson('Untag', payload)).json();
            if (result.success) { showToast(result.message, 'success'); loadData(state.account.accountCode); }
            else showToast(result.message, 'danger');
        } catch (err) { showToast('Error untagging: ' + err.message, 'danger'); }
        finally { setLoadingState(false); }
    }

    async function handleConfirmUntagAll() {
        bootstrap.Modal.getInstance(document.getElementById('modalUntagAllConfirm')).hide();
        if (!state.account?.accountCode) return;
        setLoadingState(true);
        try {
            const result = await (await postJson('UntagAll', { accountCode: state.account.accountCode })).json();
            if (result.success) { showToast(result.message, 'success'); loadData(state.account.accountCode); }
            else showToast(result.message, 'danger');
        } catch (err) { showToast('Error untagging all: ' + err.message, 'danger'); }
        finally { setLoadingState(false); }
    }

    async function handleAutoTagFifo() {
        if (!state.account?.accountCode) return;
        if (!confirm('Run chronological FIFO Auto-Tagging for all open debits and credits?')) return;
        const payload = {
            accountCode: state.account.accountCode,
            fromDate: document.getElementById('txtFromDate').value,
            toDate: document.getElementById('txtToDate').value
        };
        setLoadingState(true);
        try {
            const result = await (await postJson('AutoTagFifo', payload)).json();
            if (result.success) { showToast(result.message, 'success'); loadData(state.account.accountCode); }
            else showToast(result.message, 'danger');
        } catch (err) { showToast('Error in FIFO auto-tagging: ' + err.message, 'danger'); }
        finally { setLoadingState(false); }
    }

    // Account Search
    let searchDebounceTimer = null;

    function setupAccountSearch() {
        const input = document.getElementById('txtAccountName');
        const dropdown = document.getElementById('accountLookupDropdown');

        input.addEventListener('input', function () {
            const query = this.value.trim();
            clearTimeout(searchDebounceTimer);
            if (query.length < 2) { dropdown.classList.remove('show'); return; }
            searchDebounceTimer = setTimeout(async () => {
                try {
                    const res = await fetch(`${BASE}/SearchAccounts?query=${encodeURIComponent(query)}`);
                    const json = await res.json();
                    if (json.success && json.data.length > 0) {
                        dropdown.innerHTML = json.data.map(a => `
                            <button type="button" class="dropdown-item py-2 border-bottom d-flex justify-content-between align-items-center" onclick="billRecoSelectAccount('${a.accountCode}', '${a.accountName.replace(/'/g, "\\'")}')">
                                <span class="fw-semibold">${a.accountName}</span>
                                <span class="badge bg-light text-dark border">${a.accountCode}</span>
                            </button>`).join('');
                        dropdown.classList.add('show');
                    } else {
                        dropdown.innerHTML = '<div class="p-2 text-muted small text-center">No accounts found</div>';
                        dropdown.classList.add('show');
                    }
                } catch (err) { console.error(err); }
            }, 250);
        });

        document.addEventListener('click', function (e) {
            if (!input.contains(e.target) && !dropdown.contains(e.target)) dropdown.classList.remove('show');
        });

        document.getElementById('txtModalSearch').addEventListener('input', function () {
            clearTimeout(searchDebounceTimer);
            searchDebounceTimer = setTimeout(() => searchAccountsForModal(this.value.trim()), 250);
        });
    }

    window.billRecoSelectAccount = function (code, name) {
        document.getElementById('txtAccountCode').value = code;
        document.getElementById('txtAccountName').value = name;
        document.getElementById('accountLookupDropdown').classList.remove('show');
        loadData(code);
    };

    function openAccountModal() {
        new bootstrap.Modal(document.getElementById('modalAccountSearch')).show();
        setTimeout(() => { document.getElementById('txtModalSearch').focus(); searchAccountsForModal(''); }, 300);
    }

    async function searchAccountsForModal(query) {
        const tbody = document.getElementById('tbodyModalAccounts');
        tbody.innerHTML = '<tr><td colspan="3" class="text-center py-3"><span class="spinner-border spinner-border-sm me-1"></span> Searching...</td></tr>';
        try {
            const res = await fetch(`${BASE}/SearchAccounts?query=${encodeURIComponent(query)}`);
            const json = await res.json();
            if (json.success && json.data.length > 0) {
                tbody.innerHTML = json.data.map(a => `
                    <tr>
                        <td><span class="badge bg-light text-dark border font-monospace">${a.accountCode}</span></td>
                        <td class="fw-semibold">${a.accountName}</td>
                        <td class="text-center">
                            <button type="button" class="btn btn-outline-primary btn-sm py-0 px-2" onclick="billRecoChooseFromModal('${a.accountCode}', '${a.accountName.replace(/'/g, "\\'")}')">Select</button>
                        </td>
                    </tr>`).join('');
            } else {
                tbody.innerHTML = '<tr><td colspan="3" class="text-center py-3 text-muted">No accounts match your search.</td></tr>';
            }
        } catch (err) {
            tbody.innerHTML = `<tr><td colspan="3" class="text-center text-danger py-3">Error: ${err.message}</td></tr>`;
        }
    }

    window.billRecoChooseFromModal = function (code, name) {
        document.getElementById('txtAccountCode').value = code;
        document.getElementById('txtAccountName').value = name;
        bootstrap.Modal.getInstance(document.getElementById('modalAccountSearch')).hide();
        loadData(code);
    };

    // Utilities
    function formatMoney(amount) {
        if (amount == null || isNaN(amount)) return '0.00';
        return Number(amount).toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    function formatDate(dateStr) {
        if (!dateStr) return '';
        const d = new Date(dateStr);
        if (isNaN(d.getTime())) return dateStr;
        const months = ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];
        return `${String(d.getDate()).padStart(2,'0')}-${months[d.getMonth()]}-${d.getFullYear()}`;
    }

    function setLoadingState(isLoading) {
        const btnShow = document.getElementById('btnShow');
        btnShow.disabled = isLoading;
        btnShow.innerHTML = isLoading
            ? '<span class="spinner-border spinner-border-sm me-1"></span> Loading...'
            : '<i class="bi bi-arrow-repeat me-1"></i> Show';
    }

    function showToast(message, type = 'info') {
        let container = document.getElementById('toastContainer');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toastContainer';
            container.className = 'position-fixed bottom-0 end-0 p-3';
            container.style.zIndex = '9999';
            document.body.appendChild(container);
        }
        const bgClass = { success: 'bg-success text-white', danger: 'bg-danger text-white', warning: 'bg-warning text-dark' }[type] || 'bg-primary text-white';
        const toastEl = document.createElement('div');
        toastEl.className = `toast align-items-center ${bgClass} border-0 shadow`;
        toastEl.setAttribute('role', 'alert');
        toastEl.setAttribute('aria-atomic', 'true');
        toastEl.innerHTML = `<div class="d-flex"><div class="toast-body fw-semibold">${message}</div><button type="button" class="btn-close ${type === 'warning' ? '' : 'btn-close-white'} me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div>`;
        container.appendChild(toastEl);
        const bsToast = new bootstrap.Toast(toastEl, { delay: 4000 });
        bsToast.show();
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    }

})();
