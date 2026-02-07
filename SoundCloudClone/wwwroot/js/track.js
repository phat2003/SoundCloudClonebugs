/*const { ajax } = require("jquery");*/

var dataTable;
$(document).ready(function () {
    loadDataTable();

});
function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/admin/track/getall"
        },
        "columns": [
            { "data": "title", "width": "15%" },
            { "data": "artistName", "width": "15%" },
            { "data": "description", "width": "15%" },
            {
                "data": "CoverArtUrl"
                , "render": function () {
                    return `<img src="/@item.CoverArtUrl" style="width: 50px; height: 50px;" />`
                },
                "width": "15%"
            },
            {
                "data": "id"
                , "render": function (data) {
                    debugger;
                    return `
                        <div>
                        <a href="/Admin/Track/Upsert?id=${data}"
                                class="btn btn-primary">
                                <i class="bi bi-pencil"></i>
                        </a>

                        
                    `
                }
                , "width": "15%"
            },
        ]
    });
}

//function Delete(url) {
//    Swal.fire({
//        title: "Are you sure?",
//        text: "You won't be able to revert this!",
//        icon: "warning",
//        showCancelButton: true,
//        confirmButtonColor: "#3085d6",
//        cancelButtonColor: "#d33",
//        confirmButtonText: "Yes, delete it!"
//    }).then((result) => {
//        if (result.isConfirmed) {
//            $.ajax({
//                url: url,
//                type: "DELETE",
//                success: function (data) {

//                    //loadDatatable();
//                    debugger;
//                    if (data.success) {
//                        toastr.success(data.message);
//                    } else {
//                        toastr.error(data.message);
//                    }
//                }
//            })

//        }
//    });
//}