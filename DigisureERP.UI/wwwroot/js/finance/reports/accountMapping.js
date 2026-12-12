/**
 * Account Mapping & Trial Group Assignment
 * DigisureERP Finance Reports
 */

let allAccounts = [];
let leafGroups = [];
let selectedAccountCodes = new Set();
let modalTargetAccounts = [];
let modalInstance = null;
let toastInstance = null;

document.addEventListener('DOMContentLoaded', function () {
    const modalEl = document.getElementById('assignGroupModal');
    if (modalEl) modalInstance = new bootstrap.Modal(modalEl);
    const toastEl = document.getElementById('liveToast');
    if (toastEl) toastInstance = new bootstrap.Toast(toastEl, { delay: 4000 });

    setupEventHandlers();
    loadLeafGroups();
    loadAccounts();
});

function setupEventHandlers() {
    document.getElementById('btnReload').addEventListener('click', loadAccounts);
    document.getElementById('chkUnassignedOnly').addEventListener('change', loadAccounts);
    document.getElementById('mapFromDate').addEventListener('change', loadAccounts);
    document.getElementById('mapToDate').addEventListener('change', loadAccounts);
    document.getElementById('txtAccountSearch').addEventListener('input', filterTableRows);

    document.getElementById('chkSelectAll').addEventListener('change', function (e) {
        document.querySelectorAll('.row-account-chk:not([style*="display: none"])').forEach(chk => {
            chk.checked = e.target.checked;
            if (e.target.checked) selectedAccountCodes.add(chk.value);
            else selectedAccountCodes.delete(chk.value);
        });
        updateBulkButton();
    });

    document.getElementById('btnBulkAssign').addEventListener('click', function () {
        if (selectedAccountCodes.size === 0) return;
        const targets = [];
        selectedAccountCodes.forEach(code => {
            const acc = allAccounts.find(a => a.accountCode === code);
            if (acc) targets.push({ code: acc.accountCode, name: acc.accountName, groupCode: acc.groupCode });
        });
        openModal(targets);
    });

    document.getElementById('chkClearGroup').addEventListener('change', function (e) {
        const ddl = document.getElementById('ddlTrialGroup');
        ddl.value = '';
        ddl.disabled = e.target.checked;
    });

    document.getElementById('btnSaveAssignment').addEventListener('click', saveAssignment);

    const txtFilter = document.getElementById('txtGroupFilter');
    if (txtFilter) txtFilter.addEventListener('input', e => filterGroupDropdown(e.target.value));

    const btnClearFilter = document.getElementById('btnClearGroupFilter');
    if (btnClearFilter) btnClearFilter.addEventListener('click', function () {
        document.getElementById('txtGroupFilter').value = '';
        filterGroupDropdown('');
        document.getElementById('txtGroupFilter').focus();
    });
}

function loadLeafGroups() {
    fetch('/finance/reports/accountmapping/GetLeafGroups')
        .then(r => r.json())
        .then(res => {
            if (res.success && res.data) {
                leafGroups = res.data;
                filterGroupDropdown('');
                document.getElementById('statGroupsCount').textContent = leafGroups.length;
            }
        })
        .catch(err => console.error('Error loading leaf groups:', err));
}

function filterGroupDropdown(filterText, selectedValue) {
    const text = (filterText || '').toLowerCase().trim();
    const ddl = document.getElementById('ddlTrialGroup');
    const currentVal = selectedValue !== undefined ? selectedValue : ddl.value;
    ddl.innerHTML = '<option value="">-- Choose a Trial Group --</option>';

    const bsGroup = document.createElement('optgroup'); bsGroup.label = 'Balance Sheet (BS) Groups';
    const plGroup = document.createElement('optgroup'); plGroup.label = 'Profit & Loss (PL) Groups';

    let matchCount = 0;
    leafGroups.forEach(g => {
        if (!text || g.groupCode.toLowerCase().includes(text) || g.groupName.toLowerCase().includes(text) || g.statementType.toLowerCase().includes(text)) {
            matchCount++;
            const opt = document.createElement('option');
            opt.value = g.groupCode;
            opt.textContent = `[${g.groupCode}] ${g.groupName}`;
            (g.statementType === 'PL' ? plGroup : bsGroup).appendChild(opt);
        }
    });

    if (bsGroup.children.length > 0) ddl.appendChild(bsGroup);
    if (plGroup.children.length > 0) ddl.appendChild(plGroup);
    if (currentVal) ddl.value = currentVal;

    const countEl = document.getElementById('groupFilterCountInfo');
    if (countEl) countEl.textContent = text ? `Showing ${matchCount} of ${leafGroups.length} groups` : `Showing all ${leafGroups.length} groups`;
}

function loadAccounts() {
    const fromDate = document.getElementById('mapFromDate').value;
    const toDate   = document.getElementById('mapToDate').value;
    const unassignedOnly = document.getElementById('chkUnassignedOnly').checked;

    const spinner = document.getElementById('reloadSpinner');
    spinner.classList.add('spinner-border', 'spinner-border-sm');
    spinner.classList.remove('bi-arrow-clockwise');

    const tbody = document.getElementById('accountsTableBody');
    tbody.innerHTML = `<tr><td colspan="9" class="text-center py-5 text-muted"><div class="spinner-border spinner-border-sm text-primary me-2" role="status"></div>Loading accounts...</td></tr>`;

    const url = `/finance/reports/accountmapping/GetAccounts?fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&unassignedOnly=${unassignedOnly}`;

    fetch(url)
        .then(r => r.json())
        .then(res => {
            if (res.success && res.data) { allAccounts = res.data; renderAccountsTable(allAccounts); updateStats(); }
            else tbody.innerHTML = `<tr><td colspan="9" class="text-center text-danger py-4">${res.message || 'Error loading accounts.'}</td></tr>`;
        })
        .catch(err => { tbody.innerHTML = `<tr><td colspan="9" class="text-center text-danger py-4">Error: ${err.message}</td></tr>`; })
        .finally(() => {
            spinner.classList.remove('spinner-border', 'spinner-border-sm');
            spinner.classList.add('bi-arrow-clockwise');
            selectedAccountCodes.clear();
            updateBulkButton();
            document.getElementById('chkSelectAll').checked = false;
        });
}

function renderAccountsTable(accounts) {
    const tbody = document.getElementById('accountsTableBody');
    if (!accounts || accounts.length === 0) {
        tbody.innerHTML = `<tr><td colspan="9" class="text-center py-5 text-muted"><i class="bi bi-check-circle text-success fs-3 d-block mb-2"></i>No accounts found matching current filter.</td></tr>`;
        document.getElementById('footerShowingInfo').textContent = 'Showing 0 accounts';
        return;
    }

    let html = '';
    accounts.forEach(acc => {
        const isAssigned = acc.isAssigned;
        const groupBadge = isAssigned
            ? `<span class="d-inline-flex align-items-center gap-1"><i class="bi bi-check-circle-fill text-success"></i><strong>[${acc.groupCode}]</strong> ${escapeHtml(acc.groupName)}</span>`
            : `<span class="d-inline-flex align-items-center gap-1 text-warning-emphasis"><i class="bi bi-exclamation-triangle-fill"></i>Unassigned</span>`;

        const openingDisplay = acc.openingDr > 0
            ? `₹${formatNum(acc.openingDr)} Dr`
            : (acc.openingCr > 0 ? `₹${formatNum(acc.openingCr)} Cr` : '₹0.00');

        const closingDisplay = acc.closingDr > 0
            ? `<span class="text-success fw-semibold">₹${formatNum(acc.closingDr)} Dr</span>`
            : (acc.closingCr > 0 ? `<span class="text-danger fw-semibold">₹${formatNum(acc.closingCr)} Cr</span>` : '<span class="text-muted">₹0.00</span>');

        html += `
            <tr id="row-${acc.accountCode}" data-code="${acc.accountCode.toLowerCase()}" data-name="${acc.accountName.toLowerCase()}">
                <td class="text-center"><input class="form-check-input row-account-chk" type="checkbox" value="${acc.accountCode}" onchange="toggleAccountSelection('${acc.accountCode}', this.checked)" /></td>
                <td><span class="badge bg-dark-subtle text-dark font-monospace">${acc.accountCode}</span></td>
                <td class="fw-semibold text-dark">${escapeHtml(acc.accountName)}</td>
                <td>${groupBadge}</td>
                <td class="text-end font-monospace small text-muted">${openingDisplay}</td>
                <td class="text-end font-monospace small text-success">₹${formatNum(acc.txDr)}</td>
                <td class="text-end font-monospace small text-danger">₹${formatNum(acc.txCr)}</td>
                <td class="text-end font-monospace small">${closingDisplay}</td>
                <td class="text-center"><button class="btn btn-sm btn-outline-primary py-0 px-2 fw-medium" onclick="openSingleAssign('${acc.accountCode}')"><i class="bi bi-tag-fill me-1"></i>Assign</button></td>
            </tr>`;
    });

    tbody.innerHTML = html;
    document.getElementById('footerShowingInfo').textContent = `Showing ${accounts.length} account(s)`;
}

function updateStats() {
    fetch('/finance/reports/accountmapping/GetAccounts?unassignedOnly=false')
        .then(r => r.json())
        .then(res => {
            if (res.success && res.data) {
                document.getElementById('statUnassignedCount').textContent = res.data.filter(a => !a.isAssigned).length;
                document.getElementById('statAssignedCount').textContent   = res.data.filter(a => a.isAssigned).length;
                document.getElementById('statTotalCount').textContent      = res.data.length;
            }
        })
        .catch(() => {
            document.getElementById('statUnassignedCount').textContent = allAccounts.filter(a => !a.isAssigned).length;
            document.getElementById('statAssignedCount').textContent   = allAccounts.filter(a => a.isAssigned).length;
        });
}

function filterTableRows() {
    const query = document.getElementById('txtAccountSearch').value.toLowerCase().trim();
    const rows  = document.querySelectorAll('#accountsTableBody tr[data-code]');
    let visible = 0;
    rows.forEach(r => {
        const match = !query || r.getAttribute('data-code').includes(query) || r.getAttribute('data-name').includes(query);
        r.style.display = match ? '' : 'none';
        if (match) visible++;
    });
    document.getElementById('footerShowingInfo').textContent = `Showing ${visible} of ${rows.length} account(s)`;
}

function toggleAccountSelection(code, isChecked) {
    if (isChecked) selectedAccountCodes.add(code); else selectedAccountCodes.delete(code);
    updateBulkButton();
}

function updateBulkButton() {
    document.getElementById('selectedCountBadge').textContent = selectedAccountCodes.size;
    document.getElementById('btnBulkAssign').disabled = (selectedAccountCodes.size === 0);
}

function openSingleAssign(code) {
    const acc = allAccounts.find(a => a.accountCode === code);
    if (!acc) return;
    openModal([{ code: acc.accountCode, name: acc.accountName, groupCode: acc.groupCode }]);
}

function openModal(targets) {
    modalTargetAccounts = targets;
    const listEl = document.getElementById('modalTargetAccountsList');
    listEl.innerHTML = '';
    targets.forEach(t => {
        const chip = document.createElement('span');
        chip.className = 'badge bg-white text-dark border py-1 px-2 d-inline-flex align-items-center gap-1';
        chip.innerHTML = `<strong>${t.code}</strong>: ${escapeHtml(t.name)}`;
        listEl.appendChild(chip);
    });

    const ddl = document.getElementById('ddlTrialGroup');
    document.getElementById('chkClearGroup').checked = false;
    ddl.disabled = false;

    const txtFilter = document.getElementById('txtGroupFilter');
    if (txtFilter) txtFilter.value = '';

    const preselect = (targets.length === 1 && targets[0].groupCode) ? targets[0].groupCode : '';
    filterGroupDropdown('', preselect);

    if (modalInstance) modalInstance.show();
    setTimeout(() => { if (txtFilter) txtFilter.focus(); }, 400);
}

function saveAssignment() {
    const chkClear = document.getElementById('chkClearGroup').checked;
    const selectedGroup = chkClear ? '' : document.getElementById('ddlTrialGroup').value;

    if (!chkClear && !selectedGroup) { alert('Please select a Trial Group or check "Clear existing assignment".'); return; }

    const btn = document.getElementById('btnSaveAssignment');
    const spinner = document.getElementById('saveSpinner');
    btn.disabled = true;
    spinner.classList.add('spinner-border', 'spinner-border-sm');
    spinner.classList.remove('bi-check-lg');

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

    fetch('/finance/reports/accountmapping/AssignGroup', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token || '' },
        body: JSON.stringify({ accountCodes: modalTargetAccounts.map(t => t.code), groupCode: selectedGroup })
    })
    .then(r => r.json())
    .then(res => {
        if (res.success) { if (modalInstance) modalInstance.hide(); showToast(res.message); loadAccounts(); }
        else alert('Failed to save: ' + res.message);
    })
    .catch(err => alert('Error: ' + err.message))
    .finally(() => {
        btn.disabled = false;
        spinner.classList.remove('spinner-border', 'spinner-border-sm');
        spinner.classList.add('bi-check-lg');
    });
}

function showToast(msg) {
    document.getElementById('toastMessage').textContent = msg;
    if (toastInstance) toastInstance.show();
}

function formatNum(num) {
    const val = Number(num) || 0;
    return val.toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function escapeHtml(str) {
    if (!str) return '';
    return str.replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;').replace(/'/g,'&#039;');
}
