document.addEventListener("DOMContentLoaded", function () {
    var fileInput = document.getElementById("imageFile");
    var preview = document.getElementById("image-preview");
    if (fileInput && preview) {
        fileInput.addEventListener("change", function () {
            var file = fileInput.files[0];
            if (!file) return;
            if (file.size > 4 * 1024 * 1024) {
                alert("Görsel en fazla 4 MB olabilir.");
                fileInput.value = "";
                return;
            }
            preview.src = URL.createObjectURL(file);
            preview.hidden = false;
        });
    }

    var seconds = document.getElementById("DurationSeconds");
    var durationText = document.getElementById("duration-text");
    if (seconds && durationText) {
        var showDuration = function () {
            var s = parseInt(seconds.value) || 0;
            durationText.textContent = s > 0 ? Math.floor(s / 60) + " dk " + (s % 60) + " sn" : "";
        };
        seconds.addEventListener("input", showDuration);
        showDuration();
    }

    document.querySelectorAll(".confirm-form").forEach(function (form) {
        form.addEventListener("submit", function (e) {
            if (!confirm("Bu işlemi yapmak istediğinize emin misiniz?")) e.preventDefault();
        });
    });

    setTimeout(function () {
        document.querySelectorAll(".alert-success").forEach(function (a) {
            a.classList.remove("show");
        });
    }, 4000);
});
