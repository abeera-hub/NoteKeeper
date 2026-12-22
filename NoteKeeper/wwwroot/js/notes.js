document.addEventListener("DOMContentLoaded", function () {
    const editorElement = document.getElementById("editor");
    const form = document.getElementById("noteForm");
    const contentField = document.getElementById("contentField");
    const paperStyle = document.getElementById("paperStyle");
    const canvas = document.getElementById("drawingCanvas");
    let quill = null;

    if (editorElement && window.Quill) {
        quill = new Quill("#editor", {
            theme: "snow",
            modules: { toolbar: "#toolbar" },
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

    // Switch between the typed writing pad and handwriting canvas.
    const modeHint = document.getElementById("modeHint");
    const writingPanel = document.getElementById("writingPanel");
    const drawingPanel = document.getElementById("drawingPanel");

    document.querySelectorAll(".mode-tab").forEach(tab => {
        tab.addEventListener("click", function () {
            const drawing = this.dataset.mode === "drawing";
            document.querySelectorAll(".mode-tab").forEach(item => {
                const selected = item === this;
                item.classList.toggle("active", selected);
                item.setAttribute("aria-selected", selected ? "true" : "false");
            });
            if (writingPanel) {
                writingPanel.hidden = drawing;
                writingPanel.classList.toggle("active", !drawing);
            }
            if (drawingPanel) {
                drawingPanel.hidden = !drawing;
                drawingPanel.classList.toggle("active", drawing);
            }
            if (modeHint) {
                modeHint.textContent = drawing
                    ? "Draw freely on the paper below."
                    : "Type and format your notes below.";
            }
        });
    });

    if (canvas) {
        const ctx = canvas.getContext("2d");
        ctx.lineWidth = 2.2;
        ctx.lineCap = "round";
        ctx.lineJoin = "round";
        ctx.strokeStyle = "#29263b";
        let drawing = false;

        function position(event) {
            const rect = canvas.getBoundingClientRect();
            return {
                x: (event.clientX - rect.left) * (canvas.width / rect.width),
                y: (event.clientY - rect.top) * (canvas.height / rect.height)
            };
        }

        canvas.addEventListener("pointerdown", event => {
            drawing = true;
            canvas.setPointerCapture(event.pointerId);
            const point = position(event);
            ctx.beginPath();
            ctx.moveTo(point.x, point.y);
        });

        canvas.addEventListener("pointermove", event => {
            if (!drawing) return;
            const point = position(event);
            ctx.lineTo(point.x, point.y);
            ctx.stroke();
            canvas.dataset.changed = "drawn";
        });

        function stopDrawing() {
            if (!drawing) return;
            drawing = false;
            ctx.closePath();
        }
        canvas.addEventListener("pointerup", stopDrawing);
        canvas.addEventListener("pointercancel", stopDrawing);
        canvas.addEventListener("lostpointercapture", stopDrawing);

        document.getElementById("clearCanvas")?.addEventListener("click", () => {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            canvas.dataset.changed = "cleared";
        });

        if (window.noteInitialCanvas) {
            const image = new Image();
            image.onload = () => ctx.drawImage(image, 0, 0, canvas.width, canvas.height);
            image.src = window.noteInitialCanvas;
        }
    }

    form?.addEventListener("submit", function () {
        if (quill && contentField) {
            contentField.value = quill.getText().trim() ? quill.root.innerHTML : "";
        }

        const canvasData = document.getElementById("canvasData");
        if (canvas && canvasData && canvas.dataset.changed) {
            canvasData.value = canvas.dataset.changed === "cleared"
                ? ""
                : canvas.toDataURL("image/png");
        }
    });
});
