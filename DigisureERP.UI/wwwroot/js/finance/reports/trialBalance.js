/**
 * GL Trial Balance - Syncfusion TreeGrid Controller
 * DigisureERP Finance Reports
 */

let treegridObj = null;
let tbLeafGroups = [];
let targetAccountFromTree = null;
let tbModalInstance = null;
let tbToastInstance = null;
let isExporting = false;
let isExpandSubLedgers = false;

document.addEventListener('DOMContentLoaded', function () {
    try {
        const modalEl = document.getElementById('assignGroupModalTb');
        if (modalEl) tbModalInstance = new bootstrap.Modal(modalEl);
        const toastEl = document.getElementById('liveToastTb');
        if (toastEl) tbToastInstance = new bootstrap.Toast(toastEl, { delay: 4000 });
    } catch (e) { console.error('Modal/Toast init error:', e); }

    try { setupEventHandlers(); } catch (e) { console.error('Setup event handlers error:', e); }
    try { initTreeGrid(); } catch (e) { console.error('Init TreeGrid error:', e); }

    loadTrialBalance();
    loadLeafGroupsForTb();
});

function initTreeGrid() {
    if (window.ej && ej.treegrid && ej.treegrid.TreeGrid) {
        ej.treegrid.TreeGrid.Inject(
            ej.treegrid.Sort, ej.treegrid.Filter, ej.treegrid.Resize,
            ej.treegrid.ExcelExport, ej.treegrid.PdfExport, ej.treegrid.ColumnChooser
        );
    }

    treegridObj = new ej.treegrid.TreeGrid({
        dataSource: [],
        childMapping: 'children',
        treeColumnIndex: 1,
        height: '620px',
        gridLines: 'Both',
        enableHover: true,
        allowSorting: true,
        allowFiltering: true,
        filterSettings: { type: 'Menu' },
        allowResizing: true,
        allowExcelExport: true,
        showColumnChooser: true,
        columns: [
            { field: 'id', headerText: 'ID', isPrimaryKey: true, visible: false },
            { field: 'name', headerText: 'Account / Group Name', width: 370 },
            { field: 'code', headerText: 'Code', width: 110, textAlign: 'Left' },
            { field: 'statementType', headerText: 'Type', width: 85, textAlign: 'Center' },
            { field: 'openingDr', headerText: 'Opening Dr (₹)', width: 130, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'openingCr', headerText: 'Opening Cr (₹)', width: 130, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'txDr', headerText: 'Debit Tx (₹)', width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'txCr', headerText: 'Credit Tx (₹)', width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'closingDr', headerText: 'Closing Dr (₹)', width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'closingCr', headerText: 'Closing Cr (₹)', width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'actions', headerText: 'Action', width: 125, textAlign: 'Center', allowExcelExport: false, showInColumnChooser: false }
        ],
        recordClick: function (args) {
            if (!args.data || args.data.isGroup || !args.data.code) return;
            if (args.column && args.column.field === 'actions') return;
            if (args.target && (args.target.closest('.btn') || args.target.closest('a') || args.target.closest('button'))) return;

            const fromDate = document.getElementById('txtFromDate')?.value || '';
            const toDate   = document.getElementById('txtToDate')?.value || '';

            if (!args.data.isSubLedgerChild && args.data.isControlAccount && args.data.ledgerCode) {
                window.open(`/finance/reports/subledger/index?ledgerCode=${encodeURIComponent(args.data.ledgerCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`, '_blank');
            } else {
                window.open(`/finance/reports/accountstatement/index?accountCode=${encodeURIComponent(args.data.code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`, '_blank');
            }
        },
        excelQueryCellInfo: function (args) {
            if (args.column.field === 'statementType') {
                args.value = args.data.statementType || 'NA';
            }
        },
        queryCellInfo: function (args) {
            if (!(args.cell instanceof HTMLElement)) return;

            if (args.column.field === 'statementType') {
                const val = args.data.statementType;
                if (val === 'BS')      args.cell.innerHTML = '<span class="badge-bs">BS</span>';
                else if (val === 'PL') args.cell.innerHTML = '<span class="badge-pl">PL</span>';
                else                   args.cell.innerHTML = '<span class="badge-na">NA</span>';
            }

            if (!args.data.isGroup) {
                if (args.data.isSubLedgerChild) {
                    if (args.column.field === 'code') {
                        args.cell.innerHTML = `<span class="fw-semibold text-secondary font-monospace" style="font-size:0.85em;"><i class="bi bi-person-fill me-1 text-success opacity-75"></i>${escapeHtml(args.data.code)}</span>`;
                    }
                    if (args.column.field !== 'actions') {
                        args.cell.title = `Sub-Ledger account: [${args.data.code}] ${args.data.name}`;
                    }
                } else if (args.data.isControlAccount) {
                    if (args.column.field === 'code') {
                        args.cell.innerHTML = `
                            <span class="fw-bold text-success" title="Control Account for Sub-Ledger: ${escapeHtml(args.data.ledgerName || args.data.ledgerCode || '')}">
                                <i class="bi bi-diagram-3-fill me-1"></i>${escapeHtml(args.data.code)}
                            </span>
                            <span class="badge bg-success-subtle text-success border border-success-subtle ms-1" style="font-size:0.65rem;" title="Sub-Ledger: ${escapeHtml(args.data.ledgerName || '')}">
                                ${escapeHtml(args.data.ledgerCode || '')}
                            </span>`;
                    }
                    if (args.column.field !== 'actions') {
                        args.cell.title = `Click row to view Sub-Ledger Trial Balance for [${args.data.ledgerCode}] ${args.data.ledgerName}`;
                    }
                } else {
                    if (args.column.field === 'code') {
                        args.cell.innerHTML = `<span class="fw-semibold text-primary"><i class="bi bi-box-arrow-in-up-right small me-1"></i>${escapeHtml(args.data.code)}</span>`;
                    }
                    if (args.column.field !== 'actions') {
                        args.cell.title = `Click row to view Account Statement for [${args.data.code}] ${args.data.name}`;
                    }
                }
            }

            if (args.column.field === 'actions') {
                if (args.data.isGroup) {
                    if (args.data.code === 'UNASSIGNED') {
                        args.cell.innerHTML = '<a href="/finance/reports/accountmapping/index" class="btn btn-warning py-0 px-2 fw-semibold small" style="font-size:0.75rem;"><i class="bi bi-tags-fill me-1"></i>Map All</a>';
                    } else {
                        args.cell.innerHTML = '';
                    }
                } else if (args.data.isSubLedgerChild) {
                    const fromDate = document.getElementById('txtFromDate')?.value || '';
                    const toDate   = document.getElementById('txtToDate')?.value || '';
                    args.cell.innerHTML = `
                        <div class="d-flex align-items-center justify-content-center gap-1">
                            <a href="/finance/reports/accountstatement/index?accountCode=${encodeURIComponent(args.data.code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}" class="btn btn-outline-secondary py-0 px-2 fw-medium small" style="font-size:0.75rem;" title="View Statement" target="_blank" rel="noopener"><i class="bi bi-file-earmark-text"></i></a>
                        </div>`;
                } else {
                    const code      = args.data.code;
                    const name      = escapeHtml(args.data.name);
                    const parentGrp = (args.data.parentId && args.data.parentId !== 'UNASSIGNED') ? args.data.parentId : '';
                    const fromDate  = document.getElementById('txtFromDate')?.value || '';
                    const toDate    = document.getElementById('txtToDate')?.value || '';

                    if (args.data.isControlAccount) {
                        args.cell.innerHTML = `
                            <div class="d-flex align-items-center justify-content-center gap-1">
                                <a href="/finance/reports/subledger/index?ledgerCode=${encodeURIComponent(args.data.ledgerCode || '')}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}" class="btn btn-outline-success py-0 px-2 fw-medium small" style="font-size:0.75rem;" title="View Sub-Ledger Trial Balance" target="_blank" rel="noopener"><i class="bi bi-diagram-3-fill"></i></a>
                                <button class="btn btn-outline-primary py-0 px-2 fw-medium small" style="font-size:0.75rem;" onclick="openAssignModalFromTree('${code}','${name}','${parentGrp}')"><i class="bi bi-tag-fill me-1"></i>Assign</button>
                            </div>`;
                    } else {
                        args.cell.innerHTML = `
                            <div class="d-flex align-items-center justify-content-center gap-1">
                                <a href="/finance/reports/accountstatement/index?accountCode=${encodeURIComponent(code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}" class="btn btn-outline-info py-0 px-2 fw-medium small" style="font-size:0.75rem;" title="View Account Statement" target="_blank" rel="noopener"><i class="bi bi-file-earmark-text"></i></a>
                                <button class="btn btn-outline-primary py-0 px-2 fw-medium small" style="font-size:0.75rem;" onclick="openAssignModalFromTree('${code}','${name}','${parentGrp}')"><i class="bi bi-tag-fill me-1"></i>Assign</button>
                            </div>`;
                    }
                }
            }
        },
        rowDataBound: function (args) {
            if (args.data.isGroup) {
                if (args.data.groupLevel === 1 || args.data.level === 0) args.row.classList.add('row-root', 'fw-bold');
                else args.row.classList.add('row-group', 'fw-semibold');
            } else {
                args.row.classList.add('row-account');
                if (args.data.isSubLedgerChild) {
                    args.row.classList.add('row-subledger-child');
                } else if (args.data.isControlAccount) {
                    args.row.classList.add('row-control-account');
                    args.row.setAttribute('data-is-control', 'true');
                    args.row.setAttribute('data-ledger-code', args.data.ledgerCode || '');
                } else {
                    args.row.setAttribute('data-is-control', 'false');
                }
                if (args.data.code) {
                    args.row.setAttribute('data-account-code', args.data.code);
                }
            }
        }
    });

    treegridObj.appendTo('#TreeGrid');
}

function setupEventHandlers() {
    // DOM click fallback for drill-down navigation
    const treeGridEl = document.getElementById('TreeGrid');
    if (treeGridEl) {
        treeGridEl.addEventListener('click', function (e) {
            const tr = e.target.closest('tr.row-account');
            if (!tr) return;
            if (e.target.closest('.btn') || e.target.closest('a') || e.target.closest('button')) return;

            const isControl  = tr.getAttribute('data-is-control') === 'true';
            const ledgerCode = tr.getAttribute('data-ledger-code');
            const code       = tr.getAttribute('data-account-code');
            const fromDate   = document.getElementById('txtFromDate')?.value || '';
            const toDate     = document.getElementById('txtToDate')?.value || '';

            if (isControl && ledgerCode) {
                window.open(`/finance/reports/subledger/index?ledgerCode=${encodeURIComponent(ledgerCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`, '_blank');
            } else if (code) {
                window.open(`/finance/reports/accountstatement/index?accountCode=${encodeURIComponent(code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`, '_blank');
            }
        }, true);
    }

    const chkExpand = document.getElementById('chkExpandSubLedgers');
    if (chkExpand) {
        try { isExpandSubLedgers = JSON.parse(localStorage.getItem('tb_expandSubLedgers') || 'false'); chkExpand.checked = isExpandSubLedgers; } catch (e) {}
        chkExpand.addEventListener('change', function () {
            isExpandSubLedgers = this.checked;
            try { localStorage.setItem('tb_expandSubLedgers', isExpandSubLedgers); } catch (e) {}
            loadTrialBalance();
        });
    }

    document.getElementById('btnRefresh').addEventListener('click', loadTrialBalance);
    document.getElementById('btnExpandAll').addEventListener('click', function () { if (treegridObj) treegridObj.expandAll(); });
    document.getElementById('btnCollapseAll').addEventListener('click', function () { if (treegridObj) treegridObj.collapseAll(); });

    document.getElementById('btnExportExcel').addEventListener('click', function () {
        if (!treegridObj) return;
        const excludedFields = ['id', 'actions'];
        const exportColumns = treegridObj.columns
            .filter(c => c.field && !excludedFields.includes(c.field))
            .map(c => ({
                field: c.field,
                headerText: c.headerText,
                width: c.width,
                textAlign: c.textAlign,
                format: c.format || undefined
            }));
        const colSpan = exportColumns.length;
        treegridObj.excelExport({
            fileName: 'GL_Trial_Balance.xlsx',
            columns: exportColumns,
            header: {
                headerRows: 2,
                rows: [
                    { cells: [{ colSpan, value: document.getElementById('companyNameHeader').textContent, style: { fontColor: '#1e293b', fontSize: 14, hAlign: 'Center', bold: true } }] },
                    { cells: [{ colSpan, value: 'General Ledger Trial Balance with Groupings', style: { fontColor: '#64748b', fontSize: 11, hAlign: 'Center' } }] }
                ]
            }
        });
    });

    document.getElementById('btnExportPdf').addEventListener('click', function () {
        const fromDate = document.getElementById('txtFromDate').value;
        const toDate   = document.getElementById('txtToDate').value;
        const showZero = document.getElementById('chkShowZero')?.checked ?? true;
        const url = '/finance/reports/trialbalance/ExportPdf?fromDate=' + encodeURIComponent(fromDate) + '&toDate=' + encodeURIComponent(toDate) + '&showZeroBalances=' + showZero;
        window.open(url, '_blank');
    });

    document.getElementById('btnColumnChooser').addEventListener('click', function () {
        if (!treegridObj || !treegridObj.columnChooserModule) return;
        const btn = document.getElementById('btnColumnChooser');
        const rect = btn.getBoundingClientRect();
        treegridObj.columnChooserModule.openColumnChooser(rect.left, rect.bottom + window.scrollY);
    });

    let searchTimeout = null;
    document.getElementById('txtSearch').addEventListener('input', function (e) {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(() => { if (treegridObj) treegridObj.search(e.target.value.trim()); }, 300);
    });

    document.getElementById('chkClearGroupTb').addEventListener('change', function (e) {
        const ddl = document.getElementById('ddlTrialGroupTb');
        ddl.value = '';
        ddl.disabled = e.target.checked;
    });

    const txtFilterTb = document.getElementById('txtGroupFilterTb');
    if (txtFilterTb) txtFilterTb.addEventListener('input', e => filterGroupDropdownTb(e.target.value));

    const btnClearFilterTb = document.getElementById('btnClearGroupFilterTb');
    if (btnClearFilterTb) btnClearFilterTb.addEventListener('click', function () {
        document.getElementById('txtGroupFilterTb').value = '';
        filterGroupDropdownTb('');
        document.getElementById('txtGroupFilterTb').focus();
    });

    document.getElementById('btnSaveAssignmentTb').addEventListener('click', saveAssignmentFromTree);
}

function loadLeafGroupsForTb() {
    fetch('/finance/reports/accountmapping/GetLeafGroups')
        .then(r => r.json())
        .then(res => {
            if (res.success && res.data) { tbLeafGroups = res.data; filterGroupDropdownTb(''); }
        })
        .catch(err => console.error('Error loading leaf groups:', err));
}

function filterGroupDropdownTb(filterText, selectedValue) {
    const text = (filterText || '').toLowerCase().trim();
    const ddl = document.getElementById('ddlTrialGroupTb');
    const currentVal = selectedValue !== undefined ? selectedValue : ddl.value;
    ddl.innerHTML = '<option value="">-- Choose a Trial Group --</option>';

    const bsGroup = document.createElement('optgroup'); bsGroup.label = 'Balance Sheet (BS) Groups';
    const plGroup = document.createElement('optgroup'); plGroup.label = 'Profit & Loss (PL) Groups';

    let matchCount = 0;
    tbLeafGroups.forEach(g => {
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

    const countEl = document.getElementById('groupFilterCountInfoTb');
    if (countEl) countEl.textContent = text ? `Showing ${matchCount} of ${tbLeafGroups.length} groups` : `Showing all ${tbLeafGroups.length} groups`;
}

function openAssignModalFromTree(code, name, parentGrp) {
    targetAccountFromTree = { code, name };
    document.getElementById('tbModalAccountBadge').textContent = code;
    document.getElementById('tbModalAccountName').textContent = name;

    const chkClear = document.getElementById('chkClearGroupTb');
    chkClear.checked = false;
    document.getElementById('ddlTrialGroupTb').disabled = false;

    const txtFilter = document.getElementById('txtGroupFilterTb');
    if (txtFilter) txtFilter.value = '';

    const preselect = (parentGrp && parentGrp !== 'UNASSIGNED') ? parentGrp : '';
    filterGroupDropdownTb('', preselect);

    if (tbModalInstance) tbModalInstance.show();
    setTimeout(() => { if (txtFilter) txtFilter.focus(); }, 400);
}

function saveAssignmentFromTree() {
    if (!targetAccountFromTree) return;

    const chkClear = document.getElementById('chkClearGroupTb').checked;
    const selectedGroup = chkClear ? '' : document.getElementById('ddlTrialGroupTb').value;

    if (!chkClear && !selectedGroup) { alert('Please select a Trial Group or check "Clear group assignment".'); return; }

    const btn = document.getElementById('btnSaveAssignmentTb');
    const spinner = document.getElementById('saveSpinnerTb');
    btn.disabled = true;
    spinner.classList.add('spinner-border', 'spinner-border-sm');
    spinner.classList.remove('bi-check-lg');

    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

    fetch('/finance/reports/accountmapping/AssignGroup', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token || '' },
        body: JSON.stringify({ accountCodes: [targetAccountFromTree.code], groupCode: selectedGroup })
    })
    .then(r => r.json())
    .then(res => {
        if (res.success) { if (tbModalInstance) tbModalInstance.hide(); showTbToast(res.message); loadTrialBalance(); }
        else alert('Failed to save: ' + res.message);
    })
    .catch(err => alert('Error: ' + err.message))
    .finally(() => {
        btn.disabled = false;
        spinner.classList.remove('spinner-border', 'spinner-border-sm');
        spinner.classList.add('bi-check-lg');
    });
}

function showTbToast(msg) {
    document.getElementById('toastMessageTb').textContent = msg;
    if (tbToastInstance) tbToastInstance.show();
}

function loadTrialBalance() {
    const fromDate = document.getElementById('txtFromDate').value;
    const toDate   = document.getElementById('txtToDate').value;
    const showZero = document.getElementById('chkShowZero').checked;

    const overlay = document.getElementById('loadingOverlay');
    const spinner = document.getElementById('refreshSpinner');
    overlay.classList.remove('d-none');
    spinner.classList.add('spinner-border', 'spinner-border-sm');
    spinner.classList.remove('bi-arrow-clockwise');

    const url = `/finance/reports/trialbalance/GetData?fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&showZeroBalances=${showZero}`;

    fetch(url)
        .then(r => { if (!r.ok) throw new Error(`HTTP ${r.status}`); return r.json(); })
        .then(async result => {
            if (result.success) {
                updateDashboard(result.summary, fromDate, toDate);
                if (treegridObj && result.data) {
                    let treeData = buildTreeHierarchy(result.data);
                    if (isExpandSubLedgers) {
                        treeData = await expandSubLedgersInline(treeData, fromDate, toDate,
                            document.getElementById('chkShowZero').checked);
                    }
                    treegridObj.dataSource = treeData;
                    setTimeout(() => { try { if (treegridObj) treegridObj.expandAtLevel(1); } catch (e) {} }, 300);
                }
            } else {
                alert('Error loading data: ' + result.message);
            }
        })
        .catch(err => alert('Failed to load Trial Balance: ' + err.message))
        .finally(() => {
            overlay.classList.add('d-none');
            spinner.classList.remove('spinner-border', 'spinner-border-sm');
            spinner.classList.add('bi-arrow-clockwise');
        });
}

async function expandSubLedgersInline(treeData, fromDate, toDate, showZero) {
    // Collect all control account nodes (leaf nodes with a ledgerCode)
    const controlNodes = [];
    function collectControl(nodes) {
        nodes.forEach(n => {
            if (!n.isGroup && n.isControlAccount && n.ledgerCode) controlNodes.push(n);
            if (n.children && n.children.length) collectControl(n.children);
        });
    }
    collectControl(treeData);

    if (!controlNodes.length) return treeData;

    // Parallel fetch sub-ledger data for every control account
    const fetches = controlNodes.map(node =>
        fetch(`/finance/reports/subledger/GetData?ledgerCode=${encodeURIComponent(node.ledgerCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&showZeroBalances=${showZero}`)
            .then(r => r.ok ? r.json() : null)
            .then(res => ({ node, res }))
            .catch(() => ({ node, res: null }))
    );
    const results = await Promise.all(fetches);

    results.forEach(({ node, res }) => {
        if (!res || !res.success || !res.data || !res.data.length) return;
        node.children = res.data.map((item, idx) => ({
            id: `${node.id}_sl_${idx}`,
            parentId: node.id,
            code: item.code,
            name: item.name,
            isGroup: false,
            isControlAccount: false,
            isSubLedgerChild: true,
            ledgerCode: node.ledgerCode,
            statementType: node.statementType,
            openingDr: item.openingDr,
            openingCr: item.openingCr,
            txDr: item.txDr,
            txCr: item.txCr,
            closingDr: item.closingDr,
            closingCr: item.closingCr,
            groupLevel: (node.groupLevel || 0) + 1
        }));
    });

    return treeData;
}

function buildTreeHierarchy(flatList) {
    if (!flatList || !Array.isArray(flatList)) return [];

    const itemMap = new Map();
    flatList.forEach(item => {
        const copy = { ...item, groupLevel: item.level };
        delete copy.level;
        copy.children = [];
        itemMap.set(copy.id, copy);
    });

    const rootNodes = [];
    itemMap.forEach(item => {
        if (!item.parentId) { rootNodes.push(item); }
        else {
            const parent = itemMap.get(item.parentId);
            if (parent) parent.children.push(item);
            else rootNodes.push(item);
        }
    });

    function cleanEmptyChildren(nodes) {
        nodes.forEach(node => {
            if (node.children && node.children.length > 0) cleanEmptyChildren(node.children);
            else delete node.children;
        });
    }
    cleanEmptyChildren(rootNodes);
    return rootNodes;
}

function updateDashboard(summary, fromDate, toDate) {
    if (!summary) return;
    if (summary.companyName) document.getElementById('companyNameHeader').textContent = summary.companyName;
    if (summary.financialYear) {
        const navFy = document.getElementById('navFyBadge');
        if (navFy) navFy.innerHTML = `<i class="bi bi-calendar-event me-1"></i> ${summary.financialYear}`;
    }
    document.getElementById('dateRangeSubtitle').textContent = `From ${formatDateString(fromDate)} to ${formatDateString(toDate)}`;
    document.getElementById('cardOpeningDr').textContent = formatCurrency(summary.totalOpeningDr);
    document.getElementById('cardOpeningCr').textContent = formatCurrency(summary.totalOpeningCr);
    document.getElementById('cardTxDr').textContent = formatCurrency(summary.totalTxDr);
    document.getElementById('cardTxCr').textContent = formatCurrency(summary.totalTxCr);
    document.getElementById('cardClosingDr').textContent = formatCurrency(summary.totalClosingDr);
    document.getElementById('cardClosingCr').textContent = formatCurrency(summary.totalClosingCr);
    document.getElementById('cardTotalAccounts').textContent = summary.totalGLAccounts;
    document.getElementById('cardTotalGroups').textContent = summary.totalGroups;

    const badge = document.getElementById('balanceBadge');
    const fixBtn = document.getElementById('btnFixInvalidLedger');
    const diff = Math.abs(summary.txDifference);
    if (diff < 0.01) {
        badge.className = 'badge bg-success-subtle text-success border border-success-subtle px-3 py-2 fs-6';
        badge.innerHTML = `<i class="bi bi-check-circle-fill me-1"></i> Balanced: Difference ₹0.00`;
        if (fixBtn) fixBtn.classList.add('d-none');
    } else {
        badge.className = 'badge bg-danger-subtle text-danger border border-danger-subtle px-3 py-2 fs-6';
        badge.innerHTML = `<i class="bi bi-exclamation-triangle-fill me-1"></i> Out of Balance: Diff ${formatCurrency(diff)}`;
        if (fixBtn) fixBtn.classList.remove('d-none');
    }
}

function formatCurrency(num) {
    const val = Number(num) || 0;
    return '₹' + val.toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function formatDateString(dateStr) {
    if (!dateStr) return '';
    const parts = dateStr.split('-');
    if (parts.length === 3) return new Date(parts[0], parts[1] - 1, parts[2]).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
    return dateStr;
}

function escapeHtml(str) {
    if (!str) return '';
    return String(str).replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;').replace(/'/g,'&#039;');
}
