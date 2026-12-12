/**
 * Sub-Ledger Trial Balance - Syncfusion Grid Controller
 */

let subLedgerGridObj = null;
let ledgerDropdownObj = null;
document.addEventListener('DOMContentLoaded', function () {
    initSubLedgerGrid();
    setupEventHandlers();
    loadAvailableLedgers();
});

function initSubLedgerGrid() {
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

    subLedgerGridObj = new ej.grids.Grid({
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
        columns: [
            { field: 'code',      headerText: 'Account Code',      width: 140, textAlign: 'Left' },
            { field: 'name',      headerText: 'Sub-Account Name',   width: 340 },
            { field: 'openingDr', headerText: 'Opening Dr (₹)',     width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'openingCr', headerText: 'Opening Cr (₹)',     width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'txDr',      headerText: 'Debit Tx (₹)',       width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'txCr',      headerText: 'Credit Tx (₹)',      width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'closingDr', headerText: 'Closing Dr (₹)',     width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-dr' } },
            { field: 'closingCr', headerText: 'Closing Cr (₹)',     width: 135, textAlign: 'Right', format: 'N2', customAttributes: { class: 'col-cr' } },
            { field: 'actions',   headerText: 'Action',             width: 95,  textAlign: 'Center', allowPdfExport: false, allowExcelExport: false }
        ],
        queryCellInfo: function (args) {
            if (!args.data || !(args.cell instanceof HTMLElement)) return;

            if (args.column.field === 'code') {
                args.cell.innerHTML = `<span class="fw-semibold text-primary" style="cursor: pointer;"><i class="bi bi-box-arrow-in-up-right small me-1"></i>${escapeHtml(args.data.code)}</span>`;
            }

            if (args.column.field !== 'actions') {
                args.cell.title = `Click row to view Account Statement for [${args.data.code}] ${args.data.name}`;
            }

            if (args.column.field === 'actions') {
                const code     = args.data.code;
                const fromDate = document.getElementById('txtFromDate')?.value || '';
                const toDate   = document.getElementById('txtToDate')?.value || '';
                args.cell.innerHTML = `
                    <a href="/finance/reports/accountstatement/index?accountCode=${encodeURIComponent(code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}" class="btn btn-outline-info py-0 px-2 fw-medium small shadow-xs" style="font-size: 0.75rem;" title="View Account Statement">
                        <i class="bi bi-file-earmark-text"></i>
                    </a>`;
            }
        },
        rowDataBound: function (args) {
            args.row.classList.add('row-account');
            if (args.data.code) {
                args.row.setAttribute('data-account-code', args.data.code);
            }
        }
    });

    subLedgerGridObj.appendTo('#SubLedgerGrid');
}

function setupEventHandlers() {
    const gridEl = document.getElementById('SubLedgerGrid');
    if (gridEl) {
        gridEl.addEventListener('click', function (e) {
            const tr = e.target.closest('tr.row-account');
            if (!tr) return;

            if (e.target.closest('.btn') || e.target.closest('a') || e.target.closest('button')) return;

            const code     = tr.getAttribute('data-account-code');
            if (!code) return;

            const fromDate = document.getElementById('txtFromDate')?.value || '';
            const toDate   = document.getElementById('txtToDate')?.value || '';
            window.location.href = `/finance/reports/accountstatement/index?accountCode=${encodeURIComponent(code)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}`;
        }, true);
    }

    document.getElementById('btnRefresh').addEventListener('click', function () {
        loadSubLedgerData();
    });

    //document.getElementById('ddlLedger').addEventListener('change', function () {
    //    loadSubLedgerData();
    //});

    document.getElementById('chkShowZero').addEventListener('change', function () {
        loadSubLedgerData();
    });

    document.getElementById('btnExportExcel').addEventListener('click', function () {
        if (!subLedgerGridObj) return;
        const ledgerCode = ledgerDropdownObj?.value || '';
        subLedgerGridObj.excelExport({ fileName: `SubLedger_Trial_Balance_${ledgerCode}.xlsx` });
    });

    document.getElementById('btnExportPdf').addEventListener('click', function () {
        const ledgerCode = ledgerDropdownObj?.value || '';
        if (!ledgerCode) { alert('Please select a Ledger first.'); return; }
        const fromDate       = document.getElementById('txtFromDate').value;
        const toDate         = document.getElementById('txtToDate').value;
        const showZero       = document.getElementById('chkShowZero')?.checked ?? false;
        const url = `/finance/reports/subledger/ExportPdf?ledgerCode=${encodeURIComponent(ledgerCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&showZeroBalances=${showZero}`;
        window.open(url, '_blank');
    });
}

function loadAvailableLedgers() {

    fetch('/finance/reports/subledger/GetLedgers')
        .then(r => r.json())
        .then(res => {

            if (res.success && res.data) {

                const ddl = document.getElementById('ddlLedger');

                const preselected = ddl.getAttribute('data-preselected') || '';

                // Destroy previous instance if exists
                if (ledgerDropdownObj) {
                    ledgerDropdownObj.destroy();
                    ledgerDropdownObj = null;
                }

                ledgerDropdownObj = new ej.dropdowns.DropDownList({

                    dataSource: res.data,

                    fields: {
                        text: 'displayText',
                        value: 'ledgerCode'
                    },

                    // Prepare display text
                    allowFiltering: true,
                    filterType: 'Contains',
                    ignoreCase: true,

                    placeholder: 'Select Sub-Ledger',

                    showClearButton: true,

                    popupHeight: '300px',

                    value: preselected || null,

                    // Search configuration
                    filtering: function (e) {
                        const query = new ej.data.Query();

                        query.where(
                            'displayText',
                            'contains',
                            e.text,
                            true
                        );

                        e.updateData(res.data.map(l => ({
                            ...l,
                            displayText: `[${l.ledgerCode}] ${l.ledgerName} (${l.accountCount} accounts)`
                        })), query);
                    },

                    change: function (args) {

                        if (args.value) {
                            loadSubLedgerData();
                        }
                    }
                });

                // Prepare display field
                const ledgerData = res.data.map(l => ({
                    ...l,
                    displayText: `[${l.ledgerCode}] ${l.ledgerName} (${l.accountCount} accounts)`
                }));

                ledgerDropdownObj.dataSource = ledgerData;

                ledgerDropdownObj.appendTo('#ddlLedger');

                loadSubLedgerData();
            }
        })
        .catch(err => console.error('Error loading ledgers:', err));
}

function loadSubLedgerData() {
    const ledgerCode = ledgerDropdownObj?.value || '';
    if (!ledgerCode) return;

    const fromDate = document.getElementById('txtFromDate').value;
    const toDate   = document.getElementById('txtToDate').value;
    const showZero = document.getElementById('chkShowZero').checked;

    const overlay = document.getElementById('loadingOverlay');
    overlay.classList.remove('d-none');

    const spinner = document.getElementById('refreshSpinner');
    if (spinner) spinner.classList.add('spin-animation');

    const url = `/finance/reports/subledger/GetData?ledgerCode=${encodeURIComponent(ledgerCode)}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(toDate)}&showZeroBalances=${showZero}`;

    fetch(url)
        .then(r => r.json())
        .then(res => {
            overlay.classList.add('d-none');
            if (spinner) spinner.classList.remove('spin-animation');

            if (res.success) {
                updateUIWithSummary(res.summary);
                if (subLedgerGridObj) {
                    subLedgerGridObj.dataSource = res.data || [];
                }
            } else {
                alert('Failed to load sub-ledger data: ' + res.message);
            }
        })
        .catch(err => {
            overlay.classList.add('d-none');
            if (spinner) spinner.classList.remove('spin-animation');
            console.error('Error loading sub-ledger data:', err);
        });
}

function updateUIWithSummary(s) {
    if (!s) return;

    document.getElementById('bannerLedgerCode').textContent = s.ledgerCode || '';
    document.getElementById('bannerLedgerName').textContent = s.ledgerName || '';

    if (s.controlAccountCode) {
        document.getElementById('bannerControlAc').textContent = `Control Account: [${s.controlAccountCode}] ${s.controlAccountName || ''}`;
        document.getElementById('controlAcBadge').innerHTML = `<i class="bi bi-tag-fill me-1"></i> Control: [${escapeHtml(s.controlAccountCode)}] ${escapeHtml(s.controlAccountName || '')}`;
    } else {
        document.getElementById('bannerControlAc').textContent = 'Control Account: None';
        document.getElementById('controlAcBadge').innerHTML = '<i class="bi bi-info-circle me-1"></i> Sub-Ledger';
    }

    const fromDate = document.getElementById('txtFromDate').value;
    const toDate   = document.getElementById('txtToDate').value;
    document.getElementById('bannerPeriod').textContent = `From ${formatDisplayDate(fromDate)} to ${formatDisplayDate(toDate)}`;

    document.getElementById('cardOpeningDr').textContent       = formatCurrency(s.totalOpeningDr);
    document.getElementById('cardOpeningCr').textContent       = formatCurrency(s.totalOpeningCr);
    document.getElementById('cardTxDr').textContent            = formatCurrency(s.totalTxDr);
    document.getElementById('cardTxCr').textContent            = formatCurrency(s.totalTxCr);
    document.getElementById('cardClosingDr').textContent       = formatCurrency(s.totalClosingDr);
    document.getElementById('cardClosingCr').textContent       = formatCurrency(s.totalClosingCr);
    document.getElementById('cardSubAccountsCount').textContent = (s.totalSubAccounts || 0).toLocaleString();
}

function formatCurrency(val) {
    if (val === null || typeof val === 'undefined') return '₹0.00';
    return '₹' + Number(val).toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function formatDisplayDate(dateStr) {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    if (isNaN(d.getTime())) return dateStr;
    const months = ['Jan','Feb','Mar','Apr','May','Jun','Jul','Aug','Sep','Oct','Nov','Dec'];
    return `${d.getDate().toString().padStart(2, '0')}-${months[d.getMonth()]}-${d.getFullYear()}`;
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
