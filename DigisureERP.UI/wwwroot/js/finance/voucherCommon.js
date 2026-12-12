/**
 * voucherCommon.js
 * Shared utility functions, account modal search, cost centre picker, and validation helpers
 * for Cash, Bank, and Journal voucher entry screens.
 * Routes updated: /VoucherEntry/* -> /Finance/Activities/VoucherEntry/*
 */

window.VoucherCommon = (function () {
    let costCentresCache = null;

    // ===== NEW: GL Account Code -> Sales Party Code (shared by popup, detail modal and voucher table) =====
    let partyByAc = {};
    let partyMapPromise = null;

    function loadPartyMap() {
        if (partyMapPromise) return partyMapPromise;
        partyMapPromise = (async () => {
            try {
                const r = await fetch('/Sales/Master/Party/GetAll?_=' + Date.now(), { cache: 'no-store' });
                if (!r.ok) return;   // no Sales Party permission: party code simply won't show
                const j = await r.json();
                (Array.isArray(j) ? j : (j.result || [])).forEach(p => {
                    const k = String(p.pAcCode || '').trim().toUpperCase();
                    if (k) partyByAc[k] = p.pCode;
                });
            } catch (e) { console.error('Party map error:', e); }
        })();
        return partyMapPromise;
    }

    function getPartyCode(accountCode) {
        return partyByAc[String(accountCode || '').trim().toUpperCase()] || null;
    }

    function partyCodeBadge(accountCode) {
        const pc = getPartyCode(accountCode);
        return pc
            ? ' <span class="badge bg-info-subtle text-dark border border-info-subtle">Party Code: ' + pc + '</span>'
            : '';
    }
    // ===== END NEW =====

    function formatCurrency(val) {
        if (val === null || val === undefined || isNaN(val)) return '₹0.00';
        return new Intl.NumberFormat('en-IN', {
            style: 'currency', currency: 'INR',
            minimumFractionDigits: 2, maximumFractionDigits: 2
        }).format(val);
    }

    function showToast(title, message, isSuccess = true) {
        const container = document.getElementById('toastContainer');
        if (!container) return;
        const toastId = 'toast_' + Date.now();
        const bgClass = isSuccess ? 'bg-success text-white' : 'bg-danger text-white';
        const icon = isSuccess ? 'bi-check-circle-fill' : 'bi-exclamation-triangle-fill';
        const toastHtml = `
            <div id="${toastId}" class="toast align-items-center ${bgClass} border-0 shadow" role="alert" aria-live="assertive" aria-atomic="true">
                <div class="d-flex">
                    <div class="toast-body d-flex align-items-center gap-2">
                        <i class="bi ${icon} fs-5"></i>
                        <div><strong>${title}</strong><div>${message}</div></div>
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
                </div>
            </div>`;
        container.insertAdjacentHTML('beforeend', toastHtml);
        const toastEl = document.getElementById(toastId);
        const bsToast = new bootstrap.Toast(toastEl, { delay: 6000 });
        bsToast.show();
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    }

    async function getCostCentres() {
        if (costCentresCache) return costCentresCache;
        try {
            const resp = await fetch('/Finance/Activities/VoucherEntry/GetCostCentres');
            costCentresCache = await resp.json();
            return costCentresCache;
        } catch (e) {
            console.error('Error fetching cost centres:', e);
            return [];
        }
    }

    // Modal Account Search
    let activeAccountCallback = null;
    let activeSalesPartyOnly = false;
    let detailSalesPartyOnly = false;
    function openAccountSearchModal(callback, excludeControl = true, salesPartyOnly = false) {
        activeAccountCallback = callback;
        activeSalesPartyOnly = salesPartyOnly;
        const modalEl = document.getElementById('accountSearchModal');
        if (!modalEl) return;
        const bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);
        document.getElementById('accSearchInput').value = '';
        document.getElementById('accSearchResults').innerHTML = '<div class="text-muted p-4 text-center">Type at least 2 characters to search accounts...</div>';
        bsModal.show();
        setTimeout(() => document.getElementById('accSearchInput').focus(), 300);
    }

    let searchDebounceTimer = null;
    function setupAccountSearch() {
        const input = document.getElementById('accSearchInput');
        if (!input) return;

        input.addEventListener('input', function () {
            clearTimeout(searchDebounceTimer);
            const query = this.value.trim();
            if (query.length < 2) {
                document.getElementById('accSearchResults').innerHTML = '<div class="text-muted p-4 text-center">Type at least 2 characters to search accounts...</div>';
                return;
            }

            searchDebounceTimer = setTimeout(async () => {
                document.getElementById('accSearchResults').innerHTML = '<div class="p-4 text-center"><div class="spinner-border spinner-border-sm text-primary"></div> Searching...</div>';
                try {
                    // const resp = await fetch(`/Finance/Activities/VoucherEntry/SearchAccounts?query=${encodeURIComponent(query)}&maxResults=25`);
                    const resp = await fetch(
                        `/Finance/Activities/VoucherEntry/SearchAccounts?query=${encodeURIComponent(query)}&maxResults=25&salesPartyOnly=${activeSalesPartyOnly}`
                    );

                    if (!resp.ok) {
                        throw new Error(`Account search failed (${resp.status})`);
                    }

                    const accounts = await resp.json();
                    renderAccountResults(accounts);
                } catch (e) {
                    document.getElementById('accSearchResults').innerHTML = `<div class="text-danger p-3">Search error: ${e.message}</div>`;
                }
            }, 250);
        });
    }

    function renderAccountResults(accounts) {
        const container = document.getElementById('accSearchResults');
        if (!accounts || accounts.length === 0) {
            container.innerHTML = '<div class="text-muted p-4 text-center">No matching accounts found.</div>';
            return;
        }

        let html = '<div class="list-group list-group-flush">';
        accounts.forEach(acc => {
            const isControl = acc.isControlAccount;
            const requiresCC = acc.requiresCostCentre;
            const itemClass = isControl ? 'list-group-item-light opacity-75' : 'list-group-item-action';
            const clickAttr = isControl
                ? 'disabled title="Control Accounts cannot be posted to directly"'
                : `data-code="${acc.accountCode}" data-name="${acc.accountName}" data-cc="${requiresCC}"`;

            html += `
                <button type="button" class="list-group-item ${itemClass} d-flex justify-content-between align-items-center py-2 px-3" ${clickAttr}>
                    <div>
                        <div class="d-flex align-items-center gap-2">
                            <span class="badge bg-secondary font-monospace">${acc.accountCode}</span>
                            <span class="fw-semibold">${acc.accountName}</span>
                            ${partyCodeBadge(acc.accountCode)}
                            ${isControl ? '<span class="badge bg-warning text-dark"><i class="bi bi-shield-lock me-1"></i>Control Account</span>' : ''}
                            ${requiresCC ? '<span class="badge bg-info text-dark"><i class="bi bi-diagram-2 me-1"></i>Cost Centre Req.</span>' : ''}
                        </div>
                        ${acc.ledger ? `<small class="text-muted">Ledger: ${acc.ledger}</small>` : ''}
                    </div>
                    <div>
                        ${isControl ? '<span class="text-muted small">Select Sub-Ledger</span>' : '<span class="btn btn-sm btn-outline-primary"><i class="bi bi-check-lg"></i> Select</span>'}
                    </div>
                </button>`;
        });
        html += '</div>';
        container.innerHTML = html;

        container.querySelectorAll('button[data-code]').forEach(btn => {
            btn.addEventListener('click', function () {
                const code = this.dataset.code;
                const name = this.dataset.name;
                const requiresCC = (this.dataset.cc === 'true');
                if (activeAccountCallback) {
                    activeAccountCallback({ accountCode: code, accountName: name, requiresCostCentre: requiresCC });
                }
                const modalEl = document.getElementById('accountSearchModal');
                const bsModal = bootstrap.Modal.getInstance(modalEl);
                if (bsModal) bsModal.hide();
            });
        });
    }

    // Modal Cost Centre Selector
    let activeCostCentreCallback = null;
    async function openCostCentreModal(callback) {
        activeCostCentreCallback = callback;
        const modalEl = document.getElementById('costCentreModal');
        if (!modalEl) return;
        const bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);
        const listContainer = document.getElementById('costCentreList');
        listContainer.innerHTML = '<div class="p-4 text-center"><div class="spinner-border spinner-border-sm text-primary"></div> Loading Cost Centres...</div>';
        bsModal.show();
        const centres = await getCostCentres();
        renderCostCentres(centres);
    }

    function renderCostCentres(centres) {
        const container = document.getElementById('costCentreList');
        if (!centres || centres.length === 0) {
            container.innerHTML = '<div class="text-muted p-4 text-center">No cost centres defined.</div>';
            return;
        }
        let html = '<div class="table-responsive"><table class="table table-hover table-sm align-middle">';
        html += '<thead class="table-light"><tr><th>Main Head</th><th>Detail Head</th><th>Cost Centre</th><th>Action</th></tr></thead><tbody>';
        centres.forEach(cc => {
            html += `
                <tr>
                    <td><span class="badge bg-secondary font-monospace me-1">${cc.mainHeadCode}</span> ${cc.mainHeadName}</td>
                    <td><span class="badge bg-light text-dark border font-monospace me-1">${cc.detailHeadCode}</span> ${cc.detailHeadName}</td>
                    <td><strong>${cc.costCentreName}</strong> <small class="text-muted">(${cc.costCentreCode})</small></td>
                    <td>
                        <button type="button" class="btn btn-sm btn-outline-primary select-cc-btn"
                                data-detail="${cc.detailHeadCode}"
                                data-code="${cc.costCentreCode}"
                                data-name="${cc.costCentreName}">
                            <i class="bi bi-check-lg"></i> Select
                        </button>
                    </td>
                </tr>`;
        });
        html += '</tbody></table></div>';
        container.innerHTML = html;

        container.querySelectorAll('.select-cc-btn').forEach(btn => {
            btn.addEventListener('click', function () {
                const detail = this.dataset.detail;
                const code = parseInt(this.dataset.code, 10);
                const name = this.dataset.name;
                if (activeCostCentreCallback) {
                    activeCostCentreCallback({ detailHeadCode: detail, costCentreCode: code, costCentreName: name });
                }
                const modalEl = document.getElementById('costCentreModal');
                const bsModal = bootstrap.Modal.getInstance(modalEl);
                if (bsModal) bsModal.hide();
            });
        });
    }

    function displayValidationErrors(errors, containerId = 'validationAlertContainer') {
        const container = document.getElementById(containerId);
        if (!container) return;
        if (!errors || errors.length === 0) {
            container.innerHTML = '';
            container.classList.add('d-none');
            return;
        }
        let html = `
            <div class="alert alert-danger shadow-sm alert-dismissible fade show" role="alert">
                <div class="d-flex align-items-center gap-2 mb-2">
                    <i class="bi bi-x-circle-fill fs-5"></i>
                    <h6 class="mb-0 fw-bold">Validation Failed (${errors.length} error${errors.length > 1 ? 's' : ''})</h6>
                </div>
                <ul class="mb-0 ps-3">`;
        errors.forEach(err => {
            const linePrefix = err.lineIndex ? `<strong>Line ${err.lineIndex}:</strong> ` : '';
            html += `<li>${linePrefix}${err.message}</li>`;
        });
        html += `</ul><button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button></div>`;
        container.innerHTML = html;
        container.classList.remove('d-none');
        container.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
    }

    // Detail Line Item Entry & Edit Modal Controller
    let activeDetailModalCallback = null;

    function setupDetailEntryModal() {
        const applyBtn = document.getElementById('modalBtnApply');
        if (!applyBtn) return;

        const searchAccBtn = document.getElementById('modalBtnSearchAcc');
        const accDispInp = document.getElementById('modalAccountDisplay');
        const triggerSearch = () => {
            openAccountSearchModal(selected => {
                document.getElementById('modalAccountCode').value = selected.accountCode;
                document.getElementById('modalAccountName').value = selected.accountName;

                // NEW: show Sales Party Code along with the GL Account
                const spc = getPartyCode(selected.accountCode);
                document.getElementById('modalAccountDisplay').value =
                    `${selected.accountCode} - ${selected.accountName}` + (spc ? ` (Party Code: ${spc})` : '');

                document.getElementById('modalLineRequiresCC').value =
                    selected.requiresCostCentre ? 'true' : 'false';

                const ccNotice = document.getElementById('modalCCReqNotice');
                if (ccNotice) {
                    if (selected.requiresCostCentre) {
                        ccNotice.classList.remove('d-none');
                    } else {
                        ccNotice.classList.add('d-none');
                    }
                }

                fetch(`/Finance/Activities/VoucherEntry/GetAccountBalance?accountCode=${encodeURIComponent(selected.accountCode)}`)
                    .then(r => r.json())
                    .then(data => {
                        const badge = document.getElementById('modalAccBalanceBadge');
                        if (badge) {
                            badge.textContent = `Current Bal: ${formatCurrency(data.balance)}`;
                        }
                    })
                    .catch(() => { });

                setTimeout(() => {
                    const amtInput = document.getElementById('modalAmount');
                    if (amtInput) {
                        amtInput.focus();
                        amtInput.select();
                    }
                }, 200);
            }, true, detailSalesPartyOnly);
        };
        if (searchAccBtn) searchAccBtn.addEventListener('click', triggerSearch);
        if (accDispInp) accDispInp.addEventListener('click', triggerSearch);

        const searchModalEl = document.getElementById('accountSearchModal');
        if (searchModalEl) {
            searchModalEl.addEventListener('hidden.bs.modal', function () {
                const detailModal = document.getElementById('detailEntryModal');
                if (detailModal && detailModal.classList.contains('show')) {
                    document.body.classList.add('modal-open');
                    const accCode = document.getElementById('modalAccountCode').value;
                    if (!accCode) {
                        const searchBtn = document.getElementById('modalBtnSearchAcc');
                        if (searchBtn) searchBtn.focus();
                    }
                }
            });
        }

        const ccModalEl = document.getElementById('costCentreModal');
        if (ccModalEl) {
            ccModalEl.addEventListener('hidden.bs.modal', function () {
                const detailModal = document.getElementById('detailEntryModal');
                if (detailModal && detailModal.classList.contains('show')) {
                    document.body.classList.add('modal-open');
                    const pickCcBtn = document.getElementById('modalBtnPickCC');
                    if (pickCcBtn) pickCcBtn.focus();
                }
            });
        }

        const pickCcBtn = document.getElementById('modalBtnPickCC');
        if (pickCcBtn) {
            pickCcBtn.addEventListener('click', () => {
                openCostCentreModal(selected => {
                    document.getElementById('modalCCDetail').value = selected.detailHeadCode;
                    document.getElementById('modalCCCode').value = selected.costCentreCode;
                    document.getElementById('modalCCName').value = selected.costCentreName;
                    document.getElementById('modalCostCentreDisplay').value = `[${selected.detailHeadCode}-${selected.costCentreCode}] ${selected.costCentreName}`;
                });
            });
        }

        const clearCcBtn = document.getElementById('modalBtnClearCC');
        if (clearCcBtn) {
            clearCcBtn.addEventListener('click', () => {
                document.getElementById('modalCCDetail').value = '';
                document.getElementById('modalCCCode').value = '';
                document.getElementById('modalCCName').value = '';
                document.getElementById('modalCostCentreDisplay').value = '';
            });
        }

        applyBtn.addEventListener('click', () => {
            const alertBox = document.getElementById('modalAlertBox');
            alertBox.classList.add('d-none');
            alertBox.innerHTML = '';

            const accCode = document.getElementById('modalAccountCode').value.trim();
            const accName = document.getElementById('modalAccountName').value.trim();
            const amount = parseFloat(document.getElementById('modalAmount').value) || 0;
            const requiresCC = document.getElementById('modalLineRequiresCC').value === 'true';
            const ccDetail = document.getElementById('modalCCDetail').value.trim();
            const ccCode = parseInt(document.getElementById('modalCCCode').value, 10);
            const ccName = document.getElementById('modalCCName').value.trim();
            const drCr = document.getElementById('modalDebitCredit').value;

            const billNo = document.getElementById('modalBillNo').value.trim();
            const billDate = document.getElementById('modalBillDate').value;
            const dueDate = document.getElementById('modalDueDate').value;
            const poNo = document.getElementById('modalPONo').value.trim();
            const poDate = document.getElementById('modalPODate').value;
            const narr1 = document.getElementById('modalNarr1').value.trim();
            const narr2 = document.getElementById('modalNarr2').value.trim();
            const narr3 = document.getElementById('modalNarr3').value.trim();

            const errors = [];
            if (!accCode) errors.push('Please select a valid Account Head.');
            if (amount <= 0) errors.push('Amount must be greater than zero.');
            if (requiresCC && (!ccDetail || isNaN(ccCode))) {
                errors.push('Cost Centre is mandatory for the selected account.');
            }

            if (errors.length > 0) {
                alertBox.innerHTML = `<ul class="mb-0 ps-3">${errors.map(e => `<li>${e}</li>`).join('')}</ul>`;
                alertBox.classList.remove('d-none');
                return;
            }

            const id = document.getElementById('modalLineId').value;
            const resultItem = {
                id: id ? parseInt(id, 10) : null,
                accountCode: accCode,
                accountName: accName,
                debitCredit: drCr,
                amount: amount,
                requiresCostCentre: requiresCC,
                costCentreDetail: ccDetail || null,
                costCentreCode: isNaN(ccCode) ? null : ccCode,
                costCentreName: ccName || null,
                billNo: billNo || null,
                billDate: billDate || null,
                dueDate: dueDate || null,
                poNo: poNo || null,
                poDate: poDate || null,
                narration1: narr1 || null,
                narration2: narr2 || null,
                narration3: narr3 || null
            };

            if (activeDetailModalCallback) activeDetailModalCallback(resultItem);

            const modalEl = document.getElementById('detailEntryModal');
            const bsModal = bootstrap.Modal.getInstance(modalEl);
            if (bsModal) bsModal.hide();
        });
    }

    function openDetailEntryModal(options) {
        const modalEl = document.getElementById('detailEntryModal');
        if (!modalEl) return;

        activeDetailModalCallback = options.onApply;
        detailSalesPartyOnly = !!options.salesPartyOnly;
        //detailSalesPartyOnly = options.salesPartyOnly === true;
        const alertBox = document.getElementById('modalAlertBox');
        alertBox.classList.add('d-none');
        alertBox.innerHTML = '';

        const drCrGroup = document.getElementById('modalDrCrGroup');
        if (drCrGroup) {
            if (options.isJournal) drCrGroup.classList.remove('d-none');
            else drCrGroup.classList.add('d-none');
        }

        const item = options.item;
        const isEdit = !!item;

        document.getElementById('detailEntryModalLabel').innerHTML = isEdit
            ? `<i class="bi bi-pencil-square text-warning me-2"></i>Edit Detail Line Item #${options.rowNumber || ''}`
            : `<i class="bi bi-plus-circle text-primary me-2"></i>Add New Detail Line Item`;

        document.getElementById('modalLineId').value = isEdit ? item.id : '';
        document.getElementById('modalAccountCode').value = isEdit ? (item.accountCode || '') : '';
        document.getElementById('modalAccountName').value = isEdit ? (item.accountName || '') : '';

        // NEW: show Sales Party Code along with the GL Account (edit mode)
        const editPc = isEdit && item.accountCode ? getPartyCode(item.accountCode) : null;
        document.getElementById('modalAccountDisplay').value = isEdit && item.accountCode
            ? `${item.accountCode} - ${item.accountName}` + (editPc ? ` (Party Code: ${editPc})` : '')
            : '';

        document.getElementById('modalLineRequiresCC').value = isEdit && item.requiresCostCentre ? 'true' : 'false';

        const ccNotice = document.getElementById('modalCCReqNotice');
        if (ccNotice) {
            if (isEdit && item.requiresCostCentre) ccNotice.classList.remove('d-none');
            else ccNotice.classList.add('d-none');
        }

        document.getElementById('modalDebitCredit').value = isEdit && item.debitCredit ? item.debitCredit : (options.defaultDbCr || 'D');
        document.getElementById('modalAmount').value = isEdit && item.amount > 0 ? item.amount : '';

        document.getElementById('modalCCDetail').value = isEdit ? (item.costCentreDetail || '') : '';
        document.getElementById('modalCCCode').value = isEdit && item.costCentreCode ? item.costCentreCode : '';
        document.getElementById('modalCCName').value = isEdit ? (item.costCentreName || '') : '';
        document.getElementById('modalCostCentreDisplay').value = isEdit && item.costCentreCode ? `[${item.costCentreDetail}-${item.costCentreCode}] ${item.costCentreName}` : '';

        document.getElementById('modalBillNo').value = isEdit ? (item.billNo || '') : '';
        document.getElementById('modalBillDate').value = isEdit && item.billDate ? (item.billDate.substring(0, 10)) : '';
        document.getElementById('modalDueDate').value = isEdit && item.dueDate ? (item.dueDate.substring(0, 10)) : '';
        document.getElementById('modalPONo').value = isEdit ? (item.poNo || '') : '';
        document.getElementById('modalPODate').value = isEdit && item.poDate ? (item.poDate.substring(0, 10)) : '';

        document.getElementById('modalNarr1').value = isEdit ? (item.narration1 || '') : '';
        document.getElementById('modalNarr2').value = isEdit ? (item.narration2 || '') : '';
        document.getElementById('modalNarr3').value = isEdit ? (item.narration3 || '') : '';

        document.getElementById('modalAccBalanceBadge').textContent = '';

        const bsModal = bootstrap.Modal.getOrCreateInstance(modalEl);
        bsModal.show();
    }

    return {
        formatCurrency,
        showToast,
        getCostCentres,
        openAccountSearchModal,
        setupAccountSearch,
        openCostCentreModal,
        displayValidationErrors,
        setupDetailEntryModal,
        openDetailEntryModal,
        // NEW
        loadPartyMap,
        getPartyCode,
        partyCodeBadge
    };
})();

document.addEventListener('DOMContentLoaded', function () {
    VoucherCommon.setupAccountSearch();
    VoucherCommon.setupDetailEntryModal();
    VoucherCommon.loadPartyMap();   // NEW
});

// Multi-modal stacking safeguard
document.addEventListener('hidden.bs.modal', function () {
    if (document.querySelectorAll('.modal.show').length > 0) {
        document.body.classList.add('modal-open');
    }
});