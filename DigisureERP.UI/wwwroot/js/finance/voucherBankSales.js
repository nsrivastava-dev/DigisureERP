
window.BankSalesReceipt = (function () {
    'use strict';

    let voucher = null;
    let partyList = null;
    let finBankList = null;
    let generatedReceipt = null;   // { dataPeriod, number }
    let isLoading = false;

    const token = () =>
        document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';

    // ---------- Button state ----------
    function renderButton() {
        const btn = document.getElementById('btnOpenSalesReceipt');
        if (!btn) return;

        btn.classList.remove('d-none');
        btn.disabled = false;
        btn.innerHTML = generatedReceipt
            ? '<i class="bi bi-eye me-1"></i> View Payment Receipt'
            : '<i class="bi bi-receipt me-1"></i> Generate Payment Receipt';
    }

    function setLoading(flag) {
        isLoading = flag;

        const overlay = document.getElementById('srLoader');
        if (overlay) overlay.style.display = flag ? 'flex' : 'none';

        const btn = document.getElementById('btnOpenSalesReceipt');
        if (!btn) return;

        if (flag) {
            btn.disabled = true;
            btn.innerHTML =
                '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>' +
                'Loading...';
        } else {
            renderButton();
        }
    }

    function showMessage(icon, title, text) {
        return Swal.fire({ icon: icon, title: title, text: text || '', confirmButtonText: 'OK' });
    }

    // ---------- Lookups ----------
    async function loadList(url) {
        const r = await fetch(url + '?_=' + Date.now(), { cache: 'no-store' });
        if (!r.ok) throw new Error('Request failed: ' + url);
        const j = await r.json();
        return Array.isArray(j) ? j : (j.result || []);
    }

    async function getPartyCodeByAccount(accountCode) {
        if (!partyList) partyList = await loadList('/Sales/Master/Party/GetAll');
        const acc = String(accountCode || '').trim().toUpperCase();
        const p = partyList.find(x => String(x.pAcCode || '').trim().toUpperCase() === acc);
        return p ? p.pCode : null;
    }

    async function getSalesBankCode(acCode) {
        if (!finBankList) finBankList = await loadList('/finance/master/bank/GetAll');
        const a = String(acCode || '').trim().toUpperCase();
        const b = finBankList.find(x => String(x.bAcCode || '').trim().toUpperCase() === a);
        return b && b.bSalesBankCode ? Number(b.bSalesBankCode) : null;
    }

    async function buildModel(lines, salesBankCode) {
        return {
            partyCode: await getPartyCodeByAccount(lines[0].accountCode),
            details: lines.map((line, i) => ({
                serialNumber: i + 1,
                bankCode: salesBankCode,
                payNumber: voucher.chequeNo,
                payDate: voucher.chequeDate,
                amount: line.amount,
                voucherDataPeriod: voucher.dataPeriod,
                voucherType: voucher.voucherType,
                voucherNumber: voucher.voucherNumber,
                voucherSerialNumber: line.serialNumber
            }))
        };
    }

    // ---------- Form loading ----------
    function loadForm(model, readOnly) {
        // Safety net: never leave the button stuck in the loading state
        const safetyTimer = setTimeout(function () { setLoading(false); }, 20000);

        $(document).one('shown.bs.modal', '#paymentReceiptModal', function () {
            clearTimeout(safetyTimer);
            setLoading(false);
        });

        $.ajax({
            url: '/sales/activities/payment-receipt/LoadForm',
            type: 'POST',
            contentType: 'application/json',
            headers: { 'RequestVerificationToken': token() },
            data: JSON.stringify(model),
            success: function (html) {
                $('#paymentReceiptModal').remove();
                $('.modal-backdrop').remove();
                $('body').removeClass('modal-open').css('overflow', '');

                if (readOnly) {
                    $(document).one('shown.bs.modal', '#paymentReceiptModal', function () {
                        $('#paymentReceiptModalTitle').text('Payment Receipt (View Only)');
                        $('#btnSavePaymentReceipt').hide();
                        $('#btnAddPaymentReceiptDetail').hide();
                        $('.btnRemovePaymentReceiptDetail').hide();
                        $('#paymentReceiptModal input, #paymentReceiptModal select')
                            .not('[type=hidden]').prop('disabled', true);
                    });
                }

                $('body').append(html);
            },
            error: function (xhr) {
                clearTimeout(safetyTimer);
                setLoading(false);
                console.error('LoadForm error:', xhr.responseText);
                showMessage('error', 'Unable to Open Form',
                    'The Payment Receipt form could not be loaded. Please try again.');
            }
        });
    }

    // ---------- View existing receipt ----------
    async function viewReceipt() {
        setLoading(true);
        try {
            let dp = generatedReceipt.dataPeriod;
            if (!dp) {
                const r0 = await fetch('/sales/activities/payment-receipt/GetCurrentDataPeriod', { cache: 'no-store' });
                dp = (await r0.json()).dataPeriod;
            }

            const r = await fetch('/sales/activities/payment-receipt/GetById?dataPeriod=' + dp +
                '&number=' + generatedReceipt.number, { cache: 'no-store' });

            if (!r.ok) {
                setLoading(false);
                showMessage('error', 'Receipt Not Available',
                    'The Payment Receipt could not be loaded. Please try again.');
                return;
            }

            loadForm(await r.json(), true);
        } catch (e) {
            console.error('viewReceipt error:', e);
            setLoading(false);
            showMessage('error', 'Something Went Wrong',
                'Unable to load the Payment Receipt. Please try again.');
        }
    }

    // ---------- Generate new receipt ----------
    async function generateReceipt() {
        if (!voucher || !voucher.lines || !voucher.lines.length) {
            showMessage('info', 'No Party Found',
                'This voucher has no credited party account, so a Payment Receipt cannot be generated.');
            return;
        }

        // Group lines by party (one receipt belongs to one party)
        const groups = {};
        voucher.lines.forEach(l => {
            const k = String(l.accountCode || '').trim().toUpperCase();
            (groups[k] = groups[k] || []).push(l);
        });
        const keys = Object.keys(groups);

        let chosen;
        if (keys.length === 1) {
            chosen = groups[keys[0]];
        } else {
            const opts = {};
            keys.forEach(k => {
                opts[k] = (groups[k][0].accountName || k) + ' (' + groups[k].length + ' lines)';
            });
            const r = await Swal.fire({
                title: 'Select Party',
                text: 'This voucher has multiple parties. Choose the party for this Payment Receipt.',
                input: 'select',
                inputOptions: opts,
                showCancelButton: true,
                confirmButtonText: 'Continue'
            });
            if (!r.isConfirmed) return;
            chosen = groups[r.value];
        }

        setLoading(true);
        try {
            const salesBankCode = await getSalesBankCode(voucher.cashBankCode);
            if (!salesBankCode) {
                setLoading(false);
                showMessage('warning', 'Sales Bank Not Linked',
                    'The bank account ' + voucher.cashBankCode +
                    ' is not linked to a Sales Bank. Please set the Sales Bank in Finance > Bank master and try again.');
                return;
            }

            const model = await buildModel(chosen, salesBankCode);
            if (!model.partyCode) {
                setLoading(false);
                showMessage('warning', 'Party Not Linked',
                    'Account ' + chosen[0].accountCode +
                    ' is not linked to a Sales Party. Please link it in the Sales Party master and try again.');
                return;
            }

            loadForm(model, false);
        }
        catch (e) {
            console.error('generateReceipt error:', e);
            setLoading(false);
            showMessage('error', 'Something Went Wrong',
                'Unable to prepare the Payment Receipt. Please try again.');
        }
    }

    function open() {
        if (isLoading) return;
        return generatedReceipt ? viewReceipt() : generateReceipt();
    }

    // ---------- Check whether a receipt already exists ----------
    async function checkExisting() {
        try {
            const r = await fetch('/Finance/Activities/Voucher/GetAll?_=' + Date.now(), { cache: 'no-store' });
            if (r.ok) {
                const j = await r.json();
                const list = j.result || [];
                const row = list.find(x =>
                    Number(x.dataPeriod) === Number(voucher.dataPeriod) &&
                    String(x.type || '').trim() === String(voucher.voucherType || '').trim() &&
                    Number(x.number) === Number(voucher.voucherNumber));

                generatedReceipt = (row && row.salesReceiptNo)
                    ? { dataPeriod: row.salesReceiptDataPeriod || null, number: row.salesReceiptNo }
                    : null;
            }
        } catch (e) { console.error('checkExisting error:', e); }
        renderButton();
    }

    function init(v) {
        voucher = v;
        generatedReceipt = null;
        renderButton();
        checkExisting();
    }

    // After a receipt is saved, switch the button to "View"
    document.addEventListener('paymentReceiptCreated', function () {
        if (voucher) checkExisting();
    });

    document.addEventListener('DOMContentLoaded', function () {
        document.getElementById('btnOpenSalesReceipt')?.addEventListener('click', open);
    });

    return { init, open };
})();