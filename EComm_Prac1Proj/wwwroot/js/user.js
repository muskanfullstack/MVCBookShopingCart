var datatable;

$(document).ready(function () {
    loadTabledata();
});

function loadTabledata() {
    datatable = $('#tbldata').DataTable({
        "ajax": {
            "url": "/Admin/User/GetAll"
        },
        "columns": [
            { "data": "name", "width": "15%" },
            { "data": "email", "width": "15%" },
            { "data": "phoneNumber", "width": "15%" },
            { "data": "company.name", "defaultContent": "", "width": "15%" },
            { "data": "role", "width": "15%" },
            {
                "data": {
                    id: "id",
                    lockoutEnd: "lockoutEnd"
                },
                "render": function (data) {
                    var today = new Date().getTime();
                    var lockout = data.lockoutEnd ? new Date(data.lockoutEnd).getTime() : 0;

                    if (lockout > today) {
                        // User is locked
                        return `
                        <div class="text-center">
                            <a class="btn btn-danger text-white" style="cursor:pointer;" onclick="LockUnlock('${data.id}')">
                                <i class="fas fa-lock-open"></i> UnLock
                            </a>
                        </div>`;
                    }
                    else {
                        // User is unlocked
                        return `
                        <div class="text-center">
                            <a class="btn btn-success text-white" style="cursor:pointer;" onclick="LockUnlock('${data.id}')">
                                <i class="fas fa-lock"></i> Lock
                            </a>
                        </div>`;
                    }
                }
            }
        ]
    });
}

function LockUnlock(id) {
    $.ajax({
        url: "/Admin/User/LockUnlock",
        type: "POST",
        data: JSON.stringify(id),
        contentType: "application/json",
        success: function (data) {
            if (data.success) {
                toastr.success(data.message);
                datatable.ajax.reload();
            }
            else {
                toastr.error(data.message);
                datatable.ajax.reload();
            }
        }
    });
}