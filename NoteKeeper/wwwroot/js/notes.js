
document.addEventListener("DOMContentLoaded", function () {
    const editorElement = document.getElementById("editor");
    const form = document.getElementById("noteForm");
    const contentField = document.getElementById("contentField");
    const paperStyle = document.getElementById("paperStyle");

    let quill = null;

    if (editorElement && window.Quill) {
        quill = new Quill("#editor", {
            theme: "snow",
            modules: {
                toolbar: "#toolbar"
            },
            placeholder: "Start writing your notes..."
        });

        const initial = window.noteInitialContent || "";

        if (initial) {
            if (initial.trim().startsWith("<")) {
                quill.clipboard.dangerouslyPasteHTML(initial);
            } else {
                quill.setText(initial);
            }
        }
    }

    function updatePaper() {
        if (!editorElement || !paperStyle) return;

        editorElement.classList.remove("blank", "lined", "grid");
        editorElement.classList.add(paperStyle.value);
    }

    paperStyle?.addEventListener("change", updatePaper);
    updatePaper();

    const canvas = document.getElementById("drawingCanvas");

    if (canvas) {
        const ctx = canvas.getContext("2d");
        ctx.lineWidth = 2;
        ctx.lineCap = "round";
        ctx.strokeStyle = "#222";

        let drawing = false;

        function position(event) {
            const rect = canvas.getBoundingClientRect();

            return {
                x: (event.clientX - rect.left) *
                    (canvas.width / rect.width),
                y: (event.clientY - rect.top) *
                    (canvas.height / rect.height)
            };
        }

        canvas.addEventListener("pointerdown", event => {
            drawing = true;
            const p = position(event);
            ctx.beginPath();
            ctx.moveTo(p.x, p.y);
            canvas.setPointerCapture(event.pointerId);
        });

        canvas.addEventListener("pointermove", event => {
            if (!drawing) return;

            const p = position(event);
            ctx.lineTo(p.x, p.y);
            ctx.stroke();
            canvas.dataset.changed = "drawn";
        });

        function stopDrawing() {
            drawing = false;
            ctx.closePath();
        }

        canvas.addEventListener("pointerup", stopDrawing);
        canvas.addEventListener("pointercancel", stopDrawing);
        canvas.addEventListener("pointerleave", stopDrawing);

        document.getElementById("clearCanvas")
            ?.addEventListener("click", () => {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                canvas.dataset.changed = "cleared";
                window.noteInitialCanvas = "";
            });

        if (window.noteInitialCanvas) {
            const img = new Image();
            img.onload = () => {
                ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
            };
            img.src = window.noteInitialCanvas;
        }
    }

    form?.addEventListener("submit", function () {
        if (quill && contentField) {
            // An empty editor still contains <p><br></p>, so save it as empty.
            contentField.value = quill.getText().trim()
                ? quill.root.innerHTML
                : "";
        }

        const canvasData = document.getElementById("canvasData");

        // Only replace the saved drawing if it was actually changed.
        if (canvas && canvasData && canvas.dataset.changed) {
            const isBlank = canvas.dataset.changed === "cleared";
            canvasData.value = isBlank ? "" : canvas.toDataURL("image/png");
        }
    });
});
