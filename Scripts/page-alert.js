(function () {
    "use strict";
    var pending = [];
    function displayNext() {
        var item = pending[0];
        var previous = document.activeElement;
        var dialog = document.createElement("dialog");
        dialog.style.cssText = "position:fixed;top:1rem;margin:0 auto;width:30rem;max-width:92vw;max-height:85vh;overflow:auto;box-sizing:border-box;background:white;color:#17324d;border:1px solid #becbd7;border-top:4px solid #08699c;border-radius:6px;box-shadow:0 6px 24px #0003;padding:1rem";
        dialog.setAttribute("aria-labelledby", "page-alert-message");
        var panel = document.createElement("alert");
        panel.setAttribute("role", "alert");
        panel.style.cssText = "display:block;white-space:pre-wrap;overflow-wrap:anywhere;text-align:left";
        var message = document.createElement("div");
        message.id = "page-alert-message";
        message.textContent = item.message;
        panel.appendChild(message);
        var actions = document.createElement("div");
        actions.style.cssText = "display:flex;justify-content:flex-end;gap:.6rem;margin-top:1rem";
        panel.appendChild(actions);
        var finished = false;

        function finish(accepted) {
            if (finished) return;
            finished = true;
            dialog.close();
            dialog.remove();
            if (previous && previous.isConnected) previous.focus();
            try {
                var callback = accepted ? item.after : item.cancel;
                if (callback) callback();
            } finally {
                pending.shift();
                if (pending.length) displayNext();
            }
        }

        function addButton(label, accepted) {
            var button = document.createElement("button");
            button.type = "button";
            button.textContent = label;
            button.style.cssText = "padding:.4rem 1.3rem;border:1px solid #08699c;border-radius:4px;cursor:pointer";
            button.style.background = accepted ? "#08699c" : "white";
            button.style.color = accepted ? "white" : "#08699c";
            button.onclick = function () { finish(accepted); };
            actions.appendChild(button);
            return button;
        }

        var primary = addButton(item.confirmation ? "Yes" : "OK", true);
        var initial = item.confirmation ? addButton("No", false) : primary;
        initial.autofocus = true;
        dialog.oncancel = function (event) {
            event.preventDefault();
            finish(!item.confirmation);
        };
        dialog.onkeydown = function (event) { event.stopPropagation(); };
        dialog.appendChild(panel);
        (document.querySelector(".modal.show, .modal.in") || document.body).appendChild(dialog);
        dialog.showModal();
        initial.focus();
    }

    function enqueue(item) {
        pending.push(item);
        if (pending.length === 1) displayNext();
    }

    window.showPageAlert = function (message, after) {
        enqueue({ message: String(message), after: after });
    };

    window.showPageConfirm = function (message, yes, no) {
        enqueue({ message: String(message), confirmation: true, after: yes, cancel: no });
    };
}());
