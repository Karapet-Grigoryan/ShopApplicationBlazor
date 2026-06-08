let getItemByCodeUrl = '';

function initItem(options) {
    getItemByCodeUrl = options.getItemByCodeUrl;
}

$('#ItemType').on('change', function () {
    $('#ItemTypeHidden').val($(this).val());
});

$('#Taxable').on('change', function () {
    $('#TaxableHidden').val($(this).is(':checked'));
});

let flag = false;
$('#ItemCode').on('blur', function () {
    const itemCode = $(this).val().trim();
    if (flag) {
        $('#Description').val('').removeAttr('readonly');
        $('#ItemType').val('').prop('disabled', false);
        $('#ItemTypeHidden').val('');
        $('#Cost').val('').removeAttr('readonly');
        $('#Price').val('').removeAttr('readonly');
        $('#Quantity').val('');
        $('#Taxable').prop('checked', false).prop('disabled', false);
        $('#TaxableHidden').val('false');
        flag = false;
    }
    if (!itemCode){
        return;
    }

    $.ajax({
        url: getItemByCodeUrl,
        type: 'GET',
        data: { itemCode },
        success: function (data) {
            if (!data) { return; }

            $('#Description').val(data.description).attr('readonly', true);
            $('#ItemType').val(data.itemType).prop('disabled', true);
            $('#ItemTypeHidden').val(data.itemType);
            $('#Cost').val(data.cost).attr('readonly', true);
            $('#Price').val(data.price).attr('readonly', true);
            $('#Taxable').prop('checked', data.taxable).prop('disabled', true);
            $('#TaxableHidden').val(data.taxable ? 'true' : 'false');
            flag = true;
        },
        error: function () {
            console.error('Failed to get item.');
        }
    });
});