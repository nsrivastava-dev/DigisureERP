$(document).ready(function () {

    let grid = null;
    let detailGrid = null;
    let selectedIndent = null;
    let indentData = [];
    let detailRequest = null;

    const apiUrl = '/MATERIAL/Activity/Enquiry/GetIndentsForEnquiry';
    const detailApiUrl = '/MATERIAL/Activity/Enquiry/GetIndentDetailForEnquiry';

    // -------------------- COMMON --------------------

    function escapeHtml(value) {
        return String(value ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#039;');
    }

    function getResponseData(response) {
        if (Array.isArray(response)) return response;
        return response?.result || response?.data || [];
    }

    // -------------------- CHECKBOX SELECTION --------------------

    function checkboxTemplate(data) {
        return `
                            <input type="checkbox"
                                   class="indent-checkbox"
                                   data-indent-no="${escapeHtml(data.indentNo)}"
                                           ${selectedIndent?.indentNo == data.indentNo ? 'checked' : ''}
                                   style="width:17px;height:17px;cursor:pointer;" />
                        `;
    }

    function syncCheckboxes() {
        $('#indentGrid .indent-checkbox').each(function () {
            this.checked =
                selectedIndent?.indentNo == $(this).attr('data-indent-no');
        });
    }

    function updateSelectionUI() {

        const hasSelection = selectedIndent !== null;
        $('#btnCreateEnquiry, #btnClearSelection')
            .prop('disabled', !hasSelection);

        if (hasSelection) {
            $('#selectionInfo').html(
                '<i class="bi bi-check-circle-fill me-1" style="color:#198754"></i>' +
                'Selected Indent: <strong>' +
                escapeHtml(selectedIndent.indentNo) +
                '</strong>'
            );
        } else {
            $('#selectionInfo').text('No indent selected');
        }

        syncCheckboxes();
        const isGeneratedView = $('#chkShowGenerated').is(':checked');
        $('#btnCreateEnquiry').html(
            isGeneratedView
                ? '<i class="bi bi-person-plus"></i> Add More Vendor'
                : '<i class="bi bi-plus-circle"></i> Open Indent'
        );
    }

    $('#indentGrid')
        .off('change.indentSelection')
        .on('change.indentSelection', '.indent-checkbox', function (event) {
            event.stopPropagation();

            const indentNo = $(this).attr('data-indent-no');

            if (this.checked) {
                selectedIndent = indentData.find(
                    item => item.indentNo == indentNo
                ) || null;
            } else {
                selectedIndent = null;
            }

            updateSelectionUI();
        });

    $('#btnClearSelection').on('click', function () {
        selectedIndent = null;

        if (grid) {
            grid.clearSelection();
        }

        updateSelectionUI();
    });

    // -------------------- MASTER GRID --------------------

    function initializeGrid(data) {
        const element = document.getElementById('indentGrid');

        if (grid) {
            grid.destroy();
            grid = null;
        }

        element.innerHTML = '';

        grid = new ej.grids.Grid({
            dataSource: data,
            width: '100%',
            allowPaging: true,
            allowSorting: true,
            allowFiltering: true,
            allowResizing: true,
            filterSettings: { type: 'Excel' },
            pageSettings: {
                pageSize: 10,
                pageSizes: [5, 10, 20, 50]
            },
            toolbar: ['Search'],
            selectionSettings: {
                type: 'Single',
                mode: 'Row'
            },
            columns: [
                {
                    headerText: 'Select',
                    width: 75,
                    textAlign: 'Center',
                    allowSorting: false,
                    allowFiltering: false,
                    template: checkboxTemplate
                },
                { field: 'IndentNo', headerText: 'Indent No.', width: 120 },
                { field: 'DataPeriod', headerText: 'Data Period', width: 120 },
                { field: 'IndentDate', headerText: 'Indent Date', width: 140 },
                { field: 'IndentType', headerText: 'Indent Type', width: 150 },
                { field: 'RequiredDate', headerText: 'Required Date', width: 145 },
                { field: 'CostCentre', headerText: 'Cost Centre', width: 160 },
                { field: 'Indentor', headerText: 'Indentor', width: 170 },
                { field: 'Department', headerText: 'Department', width: 170 },
                {
                    field: 'ImExpectedConsumptionMonth',
                    headerText: 'Expected Consumption Month',
                    width: 210
                },
                { field: 'Status', headerText: 'Status', width: 125 }
            ],
            dataBound: function () {
                syncCheckboxes();
            }
        });

        grid.appendTo(element);
    }

    function loadList() {
        $.ajax({
            url: apiUrl,
            type: 'GET',
            cache: false,
            dataType: 'json',
            data: { ShowEnquiryGenerated: $('#chkShowGenerated').is(':checked') },

            success: function (response) {
                indentData = getResponseData(response);

                selectedIndent = null;

                if (grid) {
                    grid.dataSource = indentData;
                    grid.refresh();
                }

                $('#indentCount').text(
                    indentData.length +
                    (indentData.length === 1 ? ' Indent' : ' Indents')
                );

                updateSelectionUI();
            },

            error: function (xhr, status, error) {
                console.error(
                    'Error loading indents:',
                    xhr.responseText || error
                );

                if (typeof Swal !== 'undefined') {
                    Swal.fire({
                        icon: 'error',
                        title: 'Unable to Load Indents',
                        text: 'Please check the API endpoint and permissions.'
                    });
                } else {
                    alert('Unable to load indents.');
                }
            }
        });
    }
    $('#chkShowGenerated').on('change', function () {
        loadList();
    });
    // -------------------- CREATE ENQUIRY --------------------

    $('#btnCreateEnquiry').off('click').on('click', function (e) {
        e.preventDefault();

        // Permission check
        if ($(this).attr('data-has-permission') !== 'true') {
            Swal.fire({
                icon: 'warning',
                title: 'Permission Denied',
                text: "You don't have permission to create an enquiry.",
                confirmButtonText: 'OK'
            });
            return;
        }

        // Indent selection check
        if (!selectedIndent) {
            Swal.fire({
                icon: 'info',
                title: 'Select Indent',
                text: 'Please select an indent first.',
                confirmButtonText: 'OK'
            });
            return;
        }

        openEnquiryDialog(selectedIndent);
    });

    function openEnquiryDialog(indent) {
        selectedSuppliers = [];
        renderSelectedSuppliers();
        const fields = [
            ['Indent No.', 'indentNo'],
            ['Data Period', 'dataPeriod'],
            ['Indent Date', 'indentDate'],
            ['Required Date', 'requiredDate'],
            ['Indent Type', 'indentType'],
            ['Cost Centre', 'costCentre'],
            ['Indentor', 'indentor'],
            ['Department', 'department'],
            ['Expected Consumption Month', 'imExpectedConsumptionMonth'],
            ['Status', 'status']
        ];

        $('#enquiryMasterDetails').html(
            fields.map(([label, field]) => `
                                <div class="enquiry-master-item">
                                    <span class="enquiry-master-label">
                                        ${escapeHtml(label)}
                                    </span>
                                    <span class="enquiry-master-value">
                                        ${escapeHtml(indent[field] ?? '-')}
                                    </span>
                                </div>
                            `).join('')
        );

        $('#enquiryDetailError').hide().text('');
        $('#enquiryDetailLoading').hide();
        $('#enquiryDetailCount').text('0 Items');

        $('#enquiryDialog')
            .css('display', 'flex')
            .attr('aria-hidden', 'false');

        $('body').addClass('enquiry-dialog-open');

        loadIndentDetails(indent.dataPeriod, indent.indentNo);
    }

    // -------------------- DETAIL API --------------------

    function loadIndentDetails(dataPeriod, indentNo) {
        if (detailRequest) {
            detailRequest.abort();
            detailRequest = null;
        }

        if (detailGrid) {
            detailGrid.destroy();
            detailGrid = null;
        }

        $('#enquiryDetailGrid').empty();
        $('#enquiryDetailError').hide().text('');
        $('#enquiryDetailLoading').show();

        detailRequest = $.ajax({
            url: detailApiUrl,
            type: 'GET',
            cache: false,
            dataType: 'json',
            data: {
                DataPeriod: dataPeriod,
                IndentNo: indentNo
            },

            success: function (response) {
                const details = getResponseData(response);

                $('#enquiryDetailCount').text(
                    details.length +
                    (details.length === 1 ? ' Item' : ' Items')
                );

                initializeDetailGrid(details);
            },

            error: function (xhr, status, error) {
                if (status === 'abort') return;

                console.error(
                    'Error loading indent details:',
                    xhr.responseText || error
                );

                $('#enquiryDetailError')
                    .text('Unable to load indent details. Please try again.')
                    .show();
            },

            complete: function () {
                detailRequest = null;
                $('#enquiryDetailLoading').hide();
            }
        });
    }

    function initializeDetailGrid(data) {
        if (detailGrid) {
            detailGrid.destroy();
            detailGrid = null;
        }

        $('#enquiryDetailGrid').empty();

        detailGrid = new ej.grids.Grid({
            dataSource: data,
            width: '100%',
            height: 300,
            allowPaging: true,
            allowSorting: true,
            allowResizing: true,
            allowTextWrap: true,
            textWrapSettings: {
                wrapMode: 'Content'
            },
            pageSettings: {
                pageSize: 10,
                pageSizes: [5, 10, 20, 50]
            },
            columns: [
                { field: 'ItemCode', headerText: 'Item Code', width: 120 },
                { field: 'ItemName', headerText: 'Item Name', width: 220 },
                { field: 'Uom', headerText: 'UOM', width: 90 },
                {
                    field: 'Quantity',
                    headerText: 'Quantity',
                    width: 110,
                    textAlign: 'Right',
                    format: 'N2'
                },
                {
                    field: 'Stock',
                    headerText: 'Stock',
                    width: 100,
                    textAlign: 'Right',
                    format: 'N2'
                },
                {
                    field: 'OrderQuantity',
                    headerText: 'Order Quantity',
                    width: 140,
                    textAlign: 'Right',
                    format: 'N2'
                },
                {
                    field: 'Rate',
                    headerText: 'Rate',
                    width: 110,
                    textAlign: 'Right',
                    format: 'N2'
                },
                {
                    field: 'Amount',
                    headerText: 'Amount',
                    width: 130,
                    textAlign: 'Right',
                    format: 'N2'
                },
                { field: 'ExpenseName', headerText: 'Expense Name', width: 170 },
                { field: 'Narration', headerText: 'Narration', width: 220 }
            ]
        });

        detailGrid.appendTo('#enquiryDetailGrid');
    }

    // -------------------- CLOSE DIALOG --------------------

    function closeEnquiryDialog() {
        $('#enquiryDialog')
            .hide()
            .attr('aria-hidden', 'true');

        $('body').removeClass('enquiry-dialog-open');

        if (detailRequest) {
            detailRequest.abort();
            detailRequest = null;
        }

        $('#enquiryDetailLoading').hide();
    }

    $('#btnCloseEnquiryDialog, #btnCancelEnquiryDialog')
        .on('click', closeEnquiryDialog);

    //$('#enquiryDialog').on('click', function (event) {
    //    if (event.target === this) {
    //        closeEnquiryDialog();
    //    }
    //}); 

    $(document).on('keydown.enquiryDialog', function (event) {
        if (event.key === 'Escape' && $('#enquiryDialog').is(':visible')) {
            closeEnquiryDialog();
        }
    });

    // -------------------- INITIALIZE --------------------

    initializeGrid([]);
    loadList();



    let supplierMultiSelect = null;
    let allSuppliers = [];
    let selectedSuppliers = [];

    // Initialize the multi-select dropdown.
    // Populate its dataSource when your supplier API is ready.
    supplierMultiSelect = new ej.dropdowns.MultiSelect({
        dataSource: [],
        fields: {
            text: 'text',
            value: 'spCode'
        },
        mode: 'Box',
        placeholder: 'Select suppliers',
        allowFiltering: true,
        filterType: 'Contains',
        showSelectAll: true,
        showClearButton: true,
        popupHeight: '250px',


        itemTemplate: function (data) {
            return `<div>
                <div style="font-weight:600;">${escapeHtml(data.spName)}</div>
                <div style="font-size:12px;color:#6c757d;">
                    ${escapeHtml(data.spCode)}${data.city ? ' &bull; ' + escapeHtml(data.city) : ''}
                </div>
            </div>`;
        },
        valueTemplate: function (data) {
            return `<span>${escapeHtml(data.spCode)} - ${escapeHtml(data.spName)}${data.city ? ' (' + escapeHtml(data.city) + ')' : ''}</span>`;
        },

        filtering: function (e) {
            e.preventDefaultAction = true;

            const query = new ej.data.Query();

            query.where(
                new ej.data.Predicate('text', 'contains', e.text, true)
            );

            e.updateData(supplierMultiSelect.dataSource, query);
        }
    });

    supplierMultiSelect.appendTo('#supplierMultiSelect');

    // Load suppliers from GetAll endpoint
    function loadSuppliers() {
        $.ajax({
            url: '/material/master/Supplier/GetAll',
            type: 'GET',
            dataType: 'json',

            success: function (response) {
                const suppliers = Array.isArray(response)
                    ? response
                    : response.result || [];

                const getCity = s => s.spCity || s.city || '';

                const formattedSuppliers = suppliers.map(s => ({
                    ...s,
                    city: getCity(s),
                    text: `${s.spCode} - ${s.spName}` + (getCity(s) ? ` - ${getCity(s)}` : '')
                }));


                allSuppliers = formattedSuppliers;
                supplierMultiSelect.dataSource = allSuppliers;
                supplierMultiSelect.dataBind();
            },

            error: function (xhr, status, error) {
                console.error('Error loading suppliers:', xhr.responseText || error);
                alert('Unable to load suppliers.');
            }
        });
    }

    // Load suppliers when page initializes
    loadSuppliers();

    function loadEnquiredSuppliers(indent) {
        supplierMultiSelect.value = [];
        supplierMultiSelect.dataSource = [];
        supplierMultiSelect.dataBind();

        return $.ajax({
            url: '/MATERIAL/Activity/Enquiry/GetEnquiredSuppliers',
            type: 'GET',
            cache: false,
            dataType: 'json',
            data: {
                IndentNo: indent.indentNo,
                IndentDataPeriod: indent.dataPeriod
            }
        }).then(function (response) {
            const rows = getResponseData(response);
            const used = new Set(rows.map(r =>
                String(r.supplierCode ?? r.SupplierCode ?? '').trim()));

            supplierMultiSelect.dataSource =
                allSuppliers.filter(s => !used.has(String(s.spCode).trim()));
            supplierMultiSelect.dataBind();
        }).fail(function (xhr) {
            console.error('Error loading enquired suppliers:', xhr.responseText);
            Swal.fire({
                icon: 'error',
                title: 'Unable to Load Suppliers',
                text: 'Could not check existing enquiries for this indent.',
                heightAuto: false
            });
        });
    }

    // Call this function with your supplier API response.
    function populateSupplierDropdown(suppliers) {
        supplierMultiSelect.dataSource = suppliers || [];
        supplierMultiSelect.dataBind();
    }

    // Open supplier dialog.
    $('#btnChooseSupplier').on('click', function () {
        $('#supplierDialog')
            .css('display', 'flex')
            .attr('aria-hidden', 'false');

        if (selectedIndent) {
            loadEnquiredSuppliers(selectedIndent);
        }
    });
    $('#btnCloseSupplierDialog').on('click', function () {
        $('#supplierDialog')
            .css('display', 'none')
            .attr('aria-hidden', 'true');

        supplierMultiSelect.refresh();
    });

    // Add selected suppliers to table.
    $('#btnAddSuppliers').on('click', function () {
        const selectedCodes = supplierMultiSelect.value || [];

        if (selectedCodes.length === 0) {
            alert('Please select at least one supplier.');
            return;
        }

        selectedCodes.forEach(function (code) {
            // Prevent duplicate suppliers
            const exists = selectedSuppliers.some(
                s => String(s.SupplierCode) === String(code)
            );

            if (exists) return;

            const supplier = supplierMultiSelect.dataSource.find(
                s => String(s.spCode) === String(code)
            );

            if (supplier) {
                selectedSuppliers.push({
                    SupplierCode: supplier.spCode,
                    SupplierName: supplier.spName,
                    City: supplier.city || ''
                });
            }
        });

        renderSelectedSuppliers();

        supplierMultiSelect.value = [];
        supplierMultiSelect.dataBind();
    });

    // Render supplier table.
    function renderSelectedSuppliers() {
        const $table = $('#selectedSupplierTable');
        $table.empty();

        if (selectedSuppliers.length === 0) {
            $table.html(`
                    <tr>
                        <td colspan="5" class="text-center text-muted py-3">
                            No suppliers added
                        </td>
                    </tr>
                `);

            updateSupplierDisplay();
            return;
        }

        selectedSuppliers.forEach(function (supplier, index) {
            $table.append(`
                    <tr>
                        <td>${index + 1}</td>
                        <td>${escapeHtml(supplier.SupplierCode)}</td>
                        <td>${escapeHtml(supplier.SupplierName)}</td>
                        <td>${escapeHtml(supplier.City)}</td>
                        <td>
                            <button type="button"
                                    class="supplier-remove-btn"
                                    data-code="${escapeHtml(supplier.SupplierCode)}">

                                <i class="bi bi-trash"></i> Remove
                            </button>
                        </td>
                    </tr>
                `);
        });

        updateSupplierDisplay();
    }

    // Remove supplier.
    $('#selectedSupplierTable').on(
        'click',
        '.supplier-remove-btn',
        function () {
            const code = $(this).attr('data-code');

            selectedSuppliers = selectedSuppliers.filter(
                supplier => String(supplier.SupplierCode) !== String(code)
            );

            renderSelectedSuppliers();
        }
    );

    // Update supplier information in the main enquiry dialog.
    function updateSupplierDisplay() {
        if (selectedSuppliers.length === 0) {
            $('#selectedSupplierName').text('No supplier selected');
            $('#selectedSupplierDescription').text('Choose a supplier to continue.');
            return;
        }

        $('#selectedSupplierName').text(
            selectedSuppliers.length === 1
                ? selectedSuppliers[0].SupplierName
                : selectedSuppliers.length + ' suppliers selected'
        );

        $('#selectedSupplierDescription').text(
            selectedSuppliers.map(s => s.SupplierCode).join(', ')
        );
    }

    // Close supplier dialog using its buttons.
    function closeSupplierDialog() {
        $('#supplierDialog')
            .hide()
            .attr('aria-hidden', 'true');
    }

    // Create Enquiry API call
    $('#btnDoneSupplierSelection')
        .off('click')
        .on('click', function () {

            if (!selectedIndent) {
                Swal.fire('Warning', 'Please select an indent first.', 'warning');
                return;
            }

            if (selectedSuppliers.length === 0) {
                Swal.fire('Warning', 'Please add at least one supplier.', 'warning');
                return;
            }

            const enquiryData = {
                IndentNo: parseInt(selectedIndent.indentNo),
                IndentDataPeriod: parseInt(selectedIndent.dataPeriod),
                Suppliers: JSON.stringify(
                    selectedSuppliers.map(supplier => ({
                        SupplierCode: supplier.SupplierCode
                    }))
                )
            };

            // Loading SweetAlert above all dialogs
            Swal.fire({
                title: 'Creating Enquiry...',
                text: 'Please wait while your request is being processed.',
                allowOutsideClick: false,
                allowEscapeKey: false,
                showConfirmButton: false,
                heightAuto: false,
                didOpen: function () {
                    Swal.showLoading();
                }
            });

            $.ajax({
                url: '/MATERIAL/Activity/enquiry/Create',
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                data: JSON.stringify(enquiryData),

                success: function (response) {

                    console.log('Create Enquiry Response:', response);

                    const message =
                        response?.message ||
                        response?.Message ||
                        response?.responseMessage ||
                        'Enquiry created successfully.';

                    Swal.fire({
                        icon: 'success',
                        title: 'Success',
                        text: message,
                        confirmButtonText: 'OK',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        heightAuto: false
                    }).then(function () {
                        closeSupplierDialog();
                        closeEnquiryDialog();

                        // Close any remaining dialogs and refresh the page
                        $('#supplierDialog, #enquiryDialog').hide();
                        $('body').removeClass('enquiry-dialog-open');

                        window.location.reload();
                    });
                },

                error: function (xhr) {

                    console.error('Create Enquiry Error:', xhr.responseText);

                    const message =
                        xhr.responseJSON?.message ||
                        xhr.responseJSON?.Message ||
                        xhr.responseJSON?.error ||
                        'Unable to create enquiry. Please try again.';

                    Swal.fire({
                        icon: 'error',
                        title: 'Enquiry Failed',
                        text: message,
                        confirmButtonText: 'OK',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        heightAuto: false
                    });
                }
            });
        });



});
