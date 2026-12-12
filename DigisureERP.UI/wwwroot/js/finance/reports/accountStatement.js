/**
 * Account Statement (Ledger) - Syncfusion Grid Controller
 */

let statementGridObj = null;
let allAccountsList = [];

document.addEventListener('DOMContentLoaded', function () {
    initStatementGrid();
    setupEventHandlers();
    loadAccountsList();
});

function initStatementGrid() {
    if (window.ej && ej.grids && ej.grids.Grid) {
        ej.grids.Grid.Inject(
            ej.grids.Page,
            ej.grids.Sort,
            ej.grids.Filter,
            ej.grids.Resize,
            ej.grids.ExcelExport,
            ej.grids.PdfExport
        );
    }

    statementGridObj = new ej.grids.Grid({
        dataSource: [],
        height: '560px',
        gridLines: 'Both',
        enableHover: true,
        allowSorting: true,
        allowFiltering: true,
        filterSettings: { type: 'Menu' },
        allowResizing: true,
        allowPaging: true,
        pageSettings: { pageSize: 50, pageSizes: [25, 50, 100, 200, 'All'] },
        allowExcelExport: true,
        allowPdfExport: true,
        rowSelected: function (args) {
            navigateToVoucherEntry(args.data);
        },
        excelQueryCellInfo: function (args) {
            if (args.column.field === 'voucherDate' && args.data.voucherDate) {
                const d = new Date(args.data.voucherDate);
                if (!isNaN(d)) {
                    args.value = d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
                }
            }
            if (args.column.field === 'narration') {
                args.style = { wrapText: true };
            }
        },
        pdfQueryCellInfo: function (args) {
            // EJ2 PDF export cannot render HTML; output plain values for cells
            // that queryCellInfo renders as badges/dashes
            if (args.column.field === 'runningDrCr') {
                args.value = args.data.runningDrCr || '';
                args.style = {};
            }
            if (args.column.field === 'debitAmount') {
                args.value = args.data.debitAmount || 0;
            }
            if (args.column.field === 'creditAmount') {
                args.value = args.data.creditAmount || 0;
            }
            if (args.column.field === 'voucherDate' && args.data.voucherDate) {
                const d = new Date(args.data.voucherDate);
                if (!isNaN(d)) {
                    args.value = d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
                }
            }
        },
        columns: [
            { field: 'rowNum',         headerText: '#',            width: 55,  textAlign: 'Center' },
            { field: 'book',           headerText: 'Book',         width: 75,  textAlign: 'Center' },
            { field: 'voucherDate',    headerText: 'Date',         width: 110, textAlign: 'Center', format: 'dd-MMM-yyyy', type: 'date' },
            { field: 'voucherType',    headerText: 'Voucher Type', width: 145 },
            { field: 'voucherNumber',  headerText: 'Vch #',        width: 85,  textAlign: 'Right' },
            { field: 'chequeNo',       headerText: 'Chq #',        width: 95 },
            { field: 'refNo',          headerText: 'Ref #',        width: 95 },
            { field: 'debitAmount',    headerText: 'Debit (₹)',    width: 130, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'creditAmount',   headerText: 'Credit (₹)',   width: 130, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'runningBalance', headerText: 'Balance (₹)',  width: 135, textAlign: 'Right', format: 'N2' },
            { field: 'runningDrCr',    headerText: 'Dr/Cr',        width: 75,  textAlign: 'Center' },
            { field: 'narration',      headerText: 'Narration',    width: 340 }
        ],
        queryCellInfo: function (args) {
            if (!args.data || !(args.cell instanceof HTMLElement)) return;

            if (args.column.field === 'runningDrCr') {
                const val = args.data.runningDrCr;
                if (val === 'Dr') {
                    args.cell.innerHTML = '<span class="badge bg-primary-subtle text-primary border border-primary-subtle px-2 py-1">Dr</span>';
                } else if (val === 'Cr') {
                    args.cell.innerHTML = '<span class="badge bg-warning-subtle text-dark border border-warning-subtle px-2 py-1">Cr</span>';
                }
            }

            if (args.column.field === 'debitAmount' && (!args.data.debitAmount || args.data.debitAmount === 0)) {
                args.cell.innerHTML = '<span class="text-muted small">-</span>';
            }
            if (args.column.field === 'creditAmount' && (!args.data.creditAmount || args.data.creditAmount === 0)) {
                args.cell.innerHTML = '<span class="text-muted small">-</span>';
            }
        }
    });

    statementGridObj.appendTo('#StatementGrid');
}

function setupEventHandlers() {
    // ---------- View button ----------
    document.getElementById('btnLoadStatement').addEventListener('click', function () {
        loadAccountStatement();
    });

    // ---------- Account search dropdown ----------
    const txtSearch = document.getElementById('txtAccountSearch');
    const btnDropdown = document.getElementById('btnAccountDropdown');
    const hiddenCode = document.getElementById('selectedAccountCode');
    const ddlMenu = document.getElementById('accountDropdownMenu');

    function openMenu() {
        ddlMenu.classList.add('show');
        btnDropdown.setAttribute('aria-expanded', 'true');
    }
    function closeMenu() {
        ddlMenu.classList.remove('show');
        btnDropdown.setAttribute('aria-expanded', 'false');
    }

    let filterTimer;
    txtSearch.addEventListener('input', function (e) {
        hiddenCode.value = '';
        clearTimeout(filterTimer);
        filterTimer = setTimeout(() => {
            filterAccountDropdown(e.target.value);
            openMenu();
        }, 100);
    });

    txtSearch.addEventListener('focus', function () {
        this.select();
        openMenu();
    });
    txtSearch.addEventListener('click', openMenu);

    // Choose button: toggle
    btnDropdown.addEventListener('click', function (e) {
        e.preventDefault();
        e.stopPropagation();
        ddlMenu.classList.contains('show') ? closeMenu() : openMenu();
    });
    txtSearch.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            const first = ddlMenu.querySelector('.account-item');
            if (first) first.click();
        } else if (e.key === 'Escape') {
            closeMenu();
        }
    });

    // Item click
    ddlMenu.addEventListener('click', function (e) {
        const item = e.target.closest('.account-item');
        if (!item) return;
        e.preventDefault();
        selectAccount(item.dataset.code, item.dataset.name);
    });

    document.addEventListener('click', function (e) {
        if (!e.target.closest('.input-group')) closeMenu();
    });

    // ---------- Excel export ----------
    document.getElementById('btnExportExcel').addEventListener('click', function () {
        if (!statementGridObj) return;
        const acCode    = document.getElementById('selectedAccountCode').value || 'Account';
        const acName    = document.getElementById('bannerAccountName').textContent || acCode;
        const company   = document.getElementById('companyNameHeader').textContent || '';
        const dateRange = document.getElementById('bannerDateRange').textContent || '';
        const openBal   = document.getElementById('cardOpeningBal').textContent || '';
        const openDrCr  = document.getElementById('badgeOpeningDrCr').textContent || '';
        const closeBal  = document.getElementById('cardClosingBal').textContent || '';
        const closeDrCr = document.getElementById('badgeClosingDrCr').textContent || '';
        const totDr     = document.getElementById('cardPeriodDebit').textContent || '';
        const totCr     = document.getElementById('cardPeriodCredit').textContent || '';

        const hStyle  = { fontColor: '#1e293b', fontSize: 10, hAlign: 'Left', bold: true };
        const subStyle = { fontColor: '#374151', fontSize: 10, hAlign: 'Left' };
        const lblStyle = { fontColor: '#6b7280', fontSize: 10, hAlign: 'Left', bold: true };
        const valStyle = { fontColor: '#1e293b', fontSize: 10, hAlign: 'Left' };

        const excelProps = {
            fileName: `Account_Statement_${acCode}.xlsx`,
            header: {
                headerRows: 7,
                rows: [
                    { cells: [{ value: company, style: hStyle }] },
                    { cells: [{ value: `Account Statement — [${acCode}] ${acName}`, style: subStyle }] },
                    { cells: [{ value: dateRange, style: { fontColor: '#6b7280', fontSize: 10, hAlign: 'Left' } }] },
                    { cells: [{ value: '' }] },
                    { cells: [
                        { value: 'Opening Balance', style: lblStyle },
                        { value: `${openBal} ${openDrCr}`, style: valStyle },
                        { value: '' },
                        { value: 'Total Debits', style: lblStyle },
                        { value: totDr,          style: valStyle },
                        { value: '' },
                        { value: 'Total Credits', style: lblStyle },
                        { value: totCr,           style: valStyle }
                    ]},
                    { cells: [
                        { value: 'Closing Balance', style: lblStyle },
                        { value: `${closeBal} ${closeDrCr}`, style: { fontColor: '#1e293b', fontSize: 10, hAlign: 'Left', bold: true } }
                    ]},
                    { cells: [{ value: '' }] }
                ]
            }
        };
        statementGridObj.excelExport(excelProps);
    });

    // ---------- PDF export (server-side) ----------
    document.getElementById('btnExportPdf').addEventListener('click', function () {
        const acCode    = document.getElementById('selectedAccountCode').value.trim();
        if (!acCode) { alert('Please select an Account first.'); return; }

        const fromDate   = document.getElementById('txtFromDate').value;
        const toDate     = document.getElementById('txtToDate').value;
        const onlyPosted = document.getElementById('chkOnlyPosted').checked;
        const showContra = document.getElementById('chkShowContra').checked;

        const url = `/finance/reports/accountstatement/ExportPdf?accountCode=${encodeURIComponent(acCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&onlyPosted=${onlyPosted}&showContra=${showContra}`;
        window.open(url, '_blank');
    });
}

function loadAccountsList() {
    fetch('/finance/reports/accountstatement/GetAccounts')
        .then(r => r.json())
        .then(res => {
            if (res.success && res.data) {
                allAccountsList = res.data;
                populateAccountDropdown(allAccountsList);

                const preselected = document.getElementById('selectedAccountCode').value;
                if (preselected) {
                    const match = allAccountsList.find(a => a.accountCode === preselected);
                    if (match) {
                        selectAccount(match.accountCode, match.accountName);
                    } else {
                        selectAccount(preselected, preselected);
                    }
                }
            }
        })
        .catch(err => console.error('Error loading accounts:', err));
}

function populateAccountDropdown(accounts) {
    const menu = document.getElementById('accountDropdownMenu');
    menu.innerHTML = '';

    if (accounts.length === 0) {
        menu.innerHTML = '<li class="p-2 text-center text-muted small">No accounts match search</li>';
        return;
    }

    accounts.slice(0, 100).forEach(acc => {
        const li = document.createElement('li');
        li.innerHTML = `
            <a class="dropdown-item account-item d-flex justify-content-between align-items-center py-2 border-bottom border-light"
               href="#" data-code="${escapeHtml(acc.accountCode)}" data-name="${escapeHtml(acc.accountName)}">
                <span class="text-truncate me-2 fw-medium text-dark">${escapeHtml(acc.accountName)}</span>
                <span class="badge bg-secondary-subtle text-secondary font-monospace">${escapeHtml(acc.accountCode)}</span>
            </a>
        `;
        menu.appendChild(li);
    });

    if (accounts.length > 100) {
        const footer = document.createElement('li');
        footer.className = 'p-2 text-center text-muted small bg-light';
        footer.textContent = `Showing 100 of ${accounts.length} accounts. Type to refine.`;
        menu.appendChild(footer);
    }
}
function filterAccountDropdown(filterText) {
    const text = (filterText || '').toLowerCase().trim();
    if (!text) {
        populateAccountDropdown(allAccountsList);
        return;
    }
    const filtered = allAccountsList.filter(a =>
        String(a.accountCode || '').toLowerCase().includes(text) ||
        String(a.accountName || '').toLowerCase().includes(text)
    );
    populateAccountDropdown(filtered);
}

function selectAccount(code, name) {
    document.getElementById('selectedAccountCode').value = code;
    document.getElementById('txtAccountSearch').value = `[${code}] ${name}`;

    const menu = document.getElementById('accountDropdownMenu');
    menu.classList.remove('show');
    document.getElementById('btnAccountDropdown').setAttribute('aria-expanded', 'false');

    loadAccountStatement();
}

function loadAccountStatement() {
    const accountCode = document.getElementById('selectedAccountCode').value.trim();
    if (!accountCode) {
        alert('Please select an Account to view statement.');
        return;
    }

    const fromDate   = document.getElementById('txtFromDate').value;
    const toDate     = document.getElementById('txtToDate').value;
    const onlyPosted = document.getElementById('chkOnlyPosted').checked;
    const showContra = document.getElementById('chkShowContra').checked;

    const overlay = document.getElementById('loadingOverlay');
    const spinner = document.getElementById('loadSpinner');

    overlay.classList.remove('d-none');
    spinner.classList.add('spinner-border', 'spinner-border-sm');
    spinner.classList.remove('bi-arrow-clockwise');

    const url = `/finance/reports/accountstatement/GetData?accountCode=${encodeURIComponent(accountCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&onlyPosted=${onlyPosted}&showContra=${showContra}`;

    fetch(url)
        .then(response => {
            if (!response.ok) throw new Error(`HTTP error ${response.status}`);
            return response.json();
        })
        .then(result => {
            if (result.success) {
                updateSummaryCards(result.summary, fromDate, toDate);
                if (statementGridObj && result.data) {
                    statementGridObj.dataSource = result.data;
                }
            } else {
                alert(`Notice: ${result.message}`);
            }
        })
        .catch(err => {
            console.error('Fetch error:', err);
            alert(`Failed to load statement: ${err.message}`);
        })
        .finally(() => {
            overlay.classList.add('d-none');
            spinner.classList.remove('spinner-border', 'spinner-border-sm');
            spinner.classList.add('bi-arrow-clockwise');
        });
}

function updateSummaryCards(summary, fromDate, toDate) {
    if (!summary) return;

    if (summary.companyName) {
        document.getElementById('companyNameHeader').textContent = summary.companyName;
    }

    const banner = document.getElementById('accountBanner');
    banner.classList.remove('d-none');
    document.getElementById('bannerAccountCode').textContent = summary.accountCode;
    document.getElementById('bannerAccountName').textContent = summary.accountName;

    const fmtFrom = formatDateString(fromDate);
    const fmtTo   = formatDateString(toDate);
    document.getElementById('bannerDateRange').textContent = `From ${fmtFrom} to ${fmtTo}`;
    document.getElementById('accountInfoSubtitle').textContent = `Statement for [${summary.accountCode}] ${summary.accountName}`;

    document.getElementById('cardOpeningBal').textContent = formatCurrency(summary.openingBalance);
    const badgeOp = document.getElementById('badgeOpeningDrCr');
    badgeOp.textContent  = summary.openingDrCr;
    badgeOp.className    = summary.openingDrCr === 'Dr'
        ? 'badge bg-primary-subtle text-primary border border-primary-subtle px-2 py-1'
        : 'badge bg-warning-subtle text-dark border border-warning-subtle px-2 py-1';

    document.getElementById('cardPeriodDebit').textContent  = formatCurrency(summary.periodDebit);
    document.getElementById('cardPeriodCredit').textContent = formatCurrency(summary.periodCredit);

    document.getElementById('cardClosingBal').textContent = formatCurrency(summary.closingBalance);
    const badgeCl = document.getElementById('badgeClosingDrCr');
    badgeCl.textContent  = summary.closingDrCr;
    badgeCl.className    = summary.closingDrCr === 'Dr'
        ? 'badge bg-primary-subtle text-primary border border-primary-subtle px-2 py-1'
        : 'badge bg-warning-subtle text-dark border border-warning-subtle px-2 py-1';

    document.getElementById('cardTxCount').textContent = summary.transactionCount;

    const topBadge = document.getElementById('balanceBadge');
    topBadge.className = 'badge bg-success-subtle text-success border border-success-subtle px-3 py-2 fs-6';
    topBadge.innerHTML = `<i class="bi bi-check-circle-fill me-1"></i> Closing Balance: ${formatCurrency(summary.closingBalance)} ${summary.closingDrCr}`;
}

function formatCurrency(num) {
    const val = Number(num) || 0;
    return '₹' + val.toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function formatDateString(dateStr) {
    if (!dateStr) return '';
    const parts = dateStr.split('-');
    if (parts.length === 3) {
        const d = new Date(parts[0], parts[1] - 1, parts[2]);
        return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
    }
    return dateStr;
}

function escapeHtml(str) {
    if (!str) return '';
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');
}

function escapeJs(str) {
    if (!str) return '';
    return String(str).replace(/'/g, "\\'").replace(/"/g, '\\"');
}

function navigateToVoucherEntry(rowData) {
    if (!rowData) return;
    const book = (rowData.book || '').toUpperCase().trim();
    const voucherNumber = rowData.voucherNumber;
    if (!book || !voucherNumber) return;

    const routeMap = { 'C': 'Cash', 'B': 'Bank', 'J': 'Journal' };
    const action = routeMap[book];
    if (!action) return;

    const url = `/Finance/Activities/VoucherEntry/${action}?voucherType=${encodeURIComponent(book)}&voucherNumber=${encodeURIComponent(voucherNumber)}`;
    window.location.href = url;
}
