<%@ Page Title="Live Interview Session" Language="C#" MasterPageFile="~/Student.Master"
    AutoEventWireup="true" CodeBehind="LiveInterview.aspx.cs"
    Inherits="PlacementPrep.LiveInterview" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="head" runat="server">
    <title>Live Interview Session | Placement Prep</title>
    <style>
        .ai-chat-input-bar {
            display: flex;
            gap: 8px;
            align-items: flex-end;
            margin-top: 10px;
            padding-top: 10px;
            border-top: 1px solid #e2e8f0;
        }
        .ai-chat-textarea {
            flex: 1;
            min-height: 54px;
            max-height: 120px;
            padding: 8px 10px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font-family: inherit;
            font-size: 11.5px;
            resize: vertical;
            outline: none;
        }
        .ai-chat-textarea:focus {
            border-color: #08796e;
            box-shadow: 0 0 0 2px rgba(8, 121, 110, 0.12);
        }
        .voice-listening-pill {
            display: none;
            align-items: center;
            gap: 6px;
            font-size: 10px;
            font-weight: 700;
            color: #dc2626;
            background: #fef2f2;
            border: 1px solid #fecaca;
            padding: 4px 10px;
            border-radius: 999px;
        }
        .voice-listening-pill.active {
            display: inline-flex;
        }
        .live-webcam-video {
            position: absolute;
            inset: 0;
            width: 100%;
            height: 100%;
            object-fit: cover;
            border-radius: 10px;
            display: none;
        }
        .ai-typing-indicator {
            display: none;
            font-size: 10.5px;
            color: #08796e;
            font-weight: 600;
            padding: 6px 10px;
            background: #f0fdf9;
            border-radius: 6px;
            margin-top: 6px;
        }
        .ai-typing-indicator.active {
            display: block;
        }
    </style>
    <script type="text/javascript">
        var currentSessionId = "";
        var isSessionEnded = false;
        var isRequestInFlight = false;
        var elapsedSeconds = 0;
        var timerInterval = null;
        var isSpeakerMuted = false;
        var isMicMuted = false;
        var recognition = null;
        var isListening = false;
        var isVoiceConversationMode = false;
        var isAiSpeaking = false;
        var silenceSubmitTimer = null;
        var webcamStream = null;
        var isCameraOn = false;

        var initialMode = "<%= HttpUtility.JavaScriptStringEncode(InitialMode) %>";
        var initialRole = "<%= HttpUtility.JavaScriptStringEncode(InitialRole) %>";

        function callPageMethod(methodName, payload) {
            return fetch("LiveInterview.aspx/" + methodName, {
                method: "POST",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify(payload || {})
            }).then(function (resp) {
                if (!resp.ok) throw new Error("Server returned HTTP " + resp.status);
                return resp.json();
            }).then(function (json) {
                return json && json.d !== undefined ? json.d : json;
            });
        }

        function formatElapsed(sec) {
            var m = Math.floor(sec / 60);
            var s = sec % 60;
            return (m < 10 ? "0" : "") + m + ":" + (s < 10 ? "0" : "") + s;
        }

        function startTimer() {
            if (timerInterval) clearInterval(timerInterval);
            timerInterval = setInterval(function () {
                if (isSessionEnded) return;
                elapsedSeconds++;
                var timerEl = document.getElementById("session-elapsed-timer");
                if (timerEl) {
                    timerEl.innerHTML = 'Elapsed: <strong style="color:var(--stu-text);">' + formatElapsed(elapsedSeconds) + '</strong> / 45:00';
                }
            }, 1000);
        }

        function setTyping(show, msg) {
            var el = document.getElementById("ai-typing-indicator");
            if (!el) return;
            el.classList.toggle("active", !!show);
            if (msg) el.innerText = msg;
        }

        function setInterviewerSpeakingUi(speaking) {
            isAiSpeaking = !!speaking;
            var pulse = document.getElementById("interviewer-speaking-pulse");
            if (pulse) {
                pulse.style.opacity = speaking ? "1" : "0.25";
            }
        }

        function speakText(text, onDone) {
            if (isSpeakerMuted || !("speechSynthesis" in window) || !text) {
                setInterviewerSpeakingUi(false);
                if (onDone) onDone();
                return;
            }
            try {
                stopVoiceListening();
                window.speechSynthesis.cancel();
                setInterviewerSpeakingUi(true);

                var utter = new SpeechSynthesisUtterance(text);
                utter.rate = 1.02;
                utter.pitch = 1.0;

                var voices = window.speechSynthesis.getVoices ? window.speechSynthesis.getVoices() : [];
                var preferred = voices.find(function (v) {
                    return /en/i.test(v.lang) && /natural|google|zira|samantha|female/i.test(v.name);
                }) || voices.find(function (v) { return /en/i.test(v.lang); });
                if (preferred) utter.voice = preferred;

                utter.onend = function () {
                    setInterviewerSpeakingUi(false);
                    if (onDone) onDone();
                    else if (isVoiceConversationMode && !isSessionEnded && !isRequestInFlight && !isMicMuted) {
                        startVoiceListening();
                    }
                };
                utter.onerror = function () {
                    setInterviewerSpeakingUi(false);
                    if (onDone) onDone();
                    else if (isVoiceConversationMode && !isSessionEnded && !isRequestInFlight && !isMicMuted) {
                        startVoiceListening();
                    }
                };
                window.speechSynthesis.speak(utter);
            } catch (e) {
                setInterviewerSpeakingUi(false);
                if (onDone) onDone();
            }
        }

        function appendBubble(speaker, timestamp, text, extraStyle) {
            var panel = document.getElementById("live-transcript-panel");
            if (!panel) return;

            var bubble = document.createElement("div");
            var isInterviewer = speaker === "Interviewer";
            bubble.className = "transcript-bubble " + (isInterviewer ? "interviewer" : "candidate");
            if (extraStyle) bubble.style.borderLeft = extraStyle;

            var small = document.createElement("small");
            small.style.fontSize = "9.5px";
            small.style.fontWeight = "700";
            small.style.color = isInterviewer ? "#64748b" : "rgba(255,255,255,0.85)";
            if (!isInterviewer) small.style.textAlign = "right";
            small.textContent = (isInterviewer ? "Dr. Sarah Chen (AI)" : "You (Candidate)") + " • " + timestamp;

            var body = document.createElement("div");
            body.className = "transcript-text";
            body.textContent = text;

            bubble.appendChild(small);
            bubble.appendChild(body);
            panel.appendChild(bubble);
            panel.scrollTop = panel.scrollHeight;
        }

        function updateStagePills(stageNum) {
            var bar = document.getElementById("stage-progression-bar");
            if (!bar) return;
            var stages = ["1. Introduction", "2. Core Depth", "3. Trade-offs", "4. Scenarios"];
            var html = "";
            for (var i = 0; i < stages.length; i++) {
                var num = i + 1;
                if (num < stageNum) {
                    html += '<span class="stage-pill" style="background:#ecfdf5; color:#065f46;">&#10003; ' + stages[i] + '</span>';
                } else if (num === stageNum) {
                    html += '<span class="stage-pill current">&bull; ' + stages[i] + '</span>';
                } else {
                    html += '<span class="stage-pill">' + stages[i] + '</span>';
                }
            }
            bar.innerHTML = html;
        }

        function showLiveError(msg) {
            var box = document.getElementById("live-api-error");
            if (!box) return;
            box.style.display = msg ? "block" : "none";
            box.innerHTML = msg || "";
        }

        function initInterview() {
            setTyping(true, "Connecting to Google AI Studio (Gemini) and preparing your opening question...");
            callPageMethod("StartInterview", { mode: initialMode, targetRole: initialRole })
                .then(function (res) {
                    setTyping(false);
                    if (!res || !res.success) {
                        showLiveError((res && res.errorMessage) ? res.errorMessage : "Unable to start AI interview.");
                        appendBubble("Interviewer", "00:00", "Welcome! Please configure your Google AI Studio GeminiApiKey in Web.config so I can conduct the live AI interview.");
                        return;
                    }
                    showLiveError("");
                    currentSessionId = res.sessionId;
                    var badge = document.getElementById("stage-tracker-badge");
                    if (badge) {
                        badge.innerHTML = '<span class="engine-pulse"></span><span>LIVE GEMINI SESSION &bull; ' + res.sessionId + '</span>';
                    }
                    updateStagePills(res.stageNumber || 1);
                    appendBubble("Interviewer", res.timestamp || "00:00", res.questionText);
                    speakText(res.questionText);
                    startTimer();
                })
                .catch(function (err) {
                    setTyping(false);
                    showLiveError("Failed to initialize interview: " + err.message);
                });
        }

        function sendCandidateAnswer() {
            if (isSessionEnded || isRequestInFlight) return;
            var txtEl = document.getElementById("txtCandidateAnswer");
            if (!txtEl) return;
            var answer = (txtEl.value || "").trim();
            if (!answer) {
                txtEl.focus();
                return;
            }
            if (!currentSessionId) {
                showLiveError("Interview session is not initialized. Check your GeminiApiKey in Web.config and reload.");
                return;
            }

            if (isListening && recognition) {
                try { recognition.stop(); } catch (e) { }
            }
            if (silenceSubmitTimer) {
                clearTimeout(silenceSubmitTimer);
                silenceSubmitTimer = null;
            }

            txtEl.value = "";
            appendBubble("Candidate", formatElapsed(elapsedSeconds), answer);
            sendAnswerPayload(answer);
        }

        function sendAnswerPayload(answer) {
            isRequestInFlight = true;
            setTyping(true, "Dr. Sarah Chen is reviewing your response and preparing the next question...");
            showLiveError("");

            var notesEl = document.getElementById("<%= txtCandidateNotes.ClientID %>");
            var notesVal = notesEl ? notesEl.value : "";

            callPageMethod("SubmitCandidateAnswer", {
                sessionId: currentSessionId,
                answerText: answer,
                elapsedSeconds: elapsedSeconds,
                notes: notesVal
            }).then(function (res) {
                isRequestInFlight = false;
                setTyping(false);
                if (!res || !res.success) {
                    var errMsg = (res && res.errorMessage) ? res.errorMessage : "AI provider failed to respond.";
                    var match = errMsg.match(/Retry after (\d+)s/i);
                    if (match && match[1]) {
                        var waitSec = parseInt(match[1], 10) + 1;
                        setTyping(true, "Free AI rate-limit cooldown: automatically retrying in " + waitSec + "s...");
                        var countdown = setInterval(function () {
                            waitSec--;
                            if (waitSec <= 0) {
                                clearInterval(countdown);
                                sendAnswerPayload(answer);
                            } else {
                                setTyping(true, "Free AI rate-limit cooldown: automatically retrying in " + waitSec + "s...");
                            }
                        }, 1000);
                        return;
                    }
                    showLiveError(errMsg);
                    return;
                }

                updateStagePills(res.stageNumber || 2);
                document.getElementById("metric-accuracy").innerText = (res.technicalAccuracy || 80) + "%";
                document.getElementById("metric-pace").innerText = (res.wpm || 130) + " wpm";
                document.getElementById("metric-concepts").innerText = (res.conceptsMatched || 5) + " / " + (res.conceptsTotal || 10);
                document.getElementById("metric-clarity").innerText = res.clarityLabel || "High";

                appendBubble("Interviewer", res.timestamp || formatElapsed(elapsedSeconds), res.interviewerReply);
                speakText(res.interviewerReply);
            }).catch(function (err) {
                isRequestInFlight = false;
                setTyping(false);
                showLiveError("Error sending answer: " + err.message);
            });
        }

        function toggleVoiceConversationMode() {
            var SpeechRec = window.SpeechRecognition || window.webkitSpeechRecognition;
            if (!SpeechRec) {
                showLiveError("Hands-free voice conversation requires Chrome or Microsoft Edge (Web Speech API).");
                return;
            }
            isVoiceConversationMode = !isVoiceConversationMode;
            var btn = document.getElementById("btnVoiceMode");
            if (btn) {
                btn.innerHTML = isVoiceConversationMode
                    ? "&#127908; Voice Chat: ON (Hands-Free)"
                    : "&#127908; Start Audio Conversation";
                btn.className = isVoiceConversationMode ? "stu-btn-primary" : "stu-btn-outline";
            }

            if (isVoiceConversationMode) {
                if (isMicMuted) {
                    var micBtn = document.getElementById("btnMic");
                    if (micBtn) toggleMic(micBtn);
                }
                if (!isAiSpeaking && !isRequestInFlight && !isSessionEnded) {
                    startVoiceListening();
                }
            } else {
                stopVoiceListening();
            }
        }

        function stopVoiceListening() {
            if (silenceSubmitTimer) {
                clearTimeout(silenceSubmitTimer);
                silenceSubmitTimer = null;
            }
            if (isListening && recognition) {
                try { recognition.onend = null; recognition.stop(); } catch (e) { }
            }
            isListening = false;
            var pill = document.getElementById("voice-listening-pill");
            if (pill) pill.classList.remove("active");
        }

        function startVoiceListening() {
            var SpeechRec = window.SpeechRecognition || window.webkitSpeechRecognition;
            if (!SpeechRec || isListening || isAiSpeaking || isMicMuted || isSessionEnded) return;

            recognition = new SpeechRec();
            recognition.lang = "en-US";
            recognition.interimResults = true;
            recognition.continuous = true;

            var txtEl = document.getElementById("txtCandidateAnswer");
            var baseText = txtEl ? txtEl.value.trim() : "";

            recognition.onstart = function () {
                isListening = true;
                var pill = document.getElementById("voice-listening-pill");
                if (pill) {
                    pill.innerText = isVoiceConversationMode ? "● Listening (auto-sends on pause)..." : "● Listening...";
                    pill.classList.add("active");
                }
            };

            recognition.onresult = function (event) {
                var transcript = "";
                for (var i = 0; i < event.results.length; i++) {
                    transcript += event.results[i][0].transcript + " ";
                }
                var full = (baseText ? baseText + " " : "") + transcript.trim();
                if (txtEl) {
                    txtEl.value = full;
                }

                if (isVoiceConversationMode && full.trim().length > 0) {
                    if (silenceSubmitTimer) clearTimeout(silenceSubmitTimer);
                    silenceSubmitTimer = setTimeout(function () {
                        if (isVoiceConversationMode && !isRequestInFlight && !isSessionEnded && txtEl && txtEl.value.trim().length > 0) {
                            sendCandidateAnswer();
                        }
                    }, 2200);
                }
            };

            recognition.onerror = function (ev) {
                isListening = false;
                var pill = document.getElementById("voice-listening-pill");
                if (pill) pill.classList.remove("active");
                if (ev && (ev.error === "not-allowed" || ev.error === "service-not-allowed")) {
                    isVoiceConversationMode = false;
                    showLiveError("Microphone permission denied. Allow microphone access in your browser to use Audio Conversation.");
                }
            };

            recognition.onend = function () {
                isListening = false;
                var pill = document.getElementById("voice-listening-pill");
                if (pill) pill.classList.remove("active");
            };

            try {
                recognition.start();
            } catch (e) { }
        }

        function toggleVoiceInput() {
            var SpeechRec = window.SpeechRecognition || window.webkitSpeechRecognition;
            if (!SpeechRec) {
                showLiveError("Browser Speech Recognition is not supported in this browser. Please use Chrome/Edge or type below.");
                return;
            }
            if (isListening) {
                stopVoiceListening();
            } else {
                startVoiceListening();
            }
        }

        function toggleMic(btn) {
            btn.classList.toggle('muted');
            isMicMuted = btn.classList.contains('muted');
            btn.title = isMicMuted ? "Unmute Microphone" : "Mute Microphone";
            var label = document.getElementById("mic-status-label");
            if (label) label.innerText = isMicMuted ? "MIC MUTED" : "MIC ON";
            if (isMicMuted && isListening && recognition) {
                try { recognition.stop(); } catch (e) { }
            }
        }

        function toggleCamera(btn) {
            var video = document.getElementById("candidate-webcam-video");
            var placeholder = document.getElementById("candidate-avatar-placeholder");
            var label = document.getElementById("cam-status-label");

            if (!isCameraOn && navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
                navigator.mediaDevices.getUserMedia({ video: true, audio: false })
                    .then(function (stream) {
                        webcamStream = stream;
                        isCameraOn = true;
                        btn.classList.remove('muted');
                        if (video) {
                            video.srcObject = stream;
                            video.style.display = "block";
                        }
                        if (placeholder) placeholder.style.display = "none";
                        if (label) label.innerText = "CAM LIVE";
                    })
                    .catch(function () {
                        btn.classList.add('muted');
                        if (label) label.innerText = "CAM BLOCKED";
                    });
            } else {
                if (webcamStream) {
                    webcamStream.getTracks().forEach(function (t) { t.stop(); });
                    webcamStream = null;
                }
                isCameraOn = false;
                btn.classList.add('muted');
                if (video) video.style.display = "none";
                if (placeholder) placeholder.style.display = "block";
                if (label) label.innerText = "CAM OFF";
            }
        }

        function toggleSpeaker(btn) {
            btn.classList.toggle('muted');
            isSpeakerMuted = btn.classList.contains('muted');
            btn.title = isSpeakerMuted ? "Unmute AI Voice" : "Mute AI Voice";
            if (isSpeakerMuted && "speechSynthesis" in window) {
                window.speechSynthesis.cancel();
            }
        }

        function endInterviewSession() {
            if (isSessionEnded) {
                openEvaluationModal();
                return;
            }
            if (!currentSessionId) {
                window.location.href = "InterviewPrep.aspx";
                return;
            }
            if (isRequestInFlight) return;

            isSessionEnded = true;
            isVoiceConversationMode = false;
            isRequestInFlight = true;
            if (timerInterval) clearInterval(timerInterval);
            if ("speechSynthesis" in window) window.speechSynthesis.cancel();
            stopVoiceListening();
            if (webcamStream) { webcamStream.getTracks().forEach(function (t) { t.stop(); }); }

            setTyping(true, "Concluding interview and generating your Gemini rubric evaluation...");
            var notesEl = document.getElementById("<%= txtCandidateNotes.ClientID %>");
            var notesVal = notesEl ? notesEl.value : "";

            callPageMethod("EndInterview", {
                sessionId: currentSessionId,
                notes: notesVal,
                elapsedSeconds: elapsedSeconds
            }).then(function (res) {
                isRequestInFlight = false;
                setTyping(false);

                var interviewerCard = document.getElementById("interviewer-video-card");
                if (interviewerCard) interviewerCard.classList.add("concluded");
                var candidateCard = document.getElementById("candidate-cam-display");
                if (candidateCard) candidateCard.classList.add("concluded");

                var interviewerStatus = document.getElementById("interviewer-status-label");
                if (interviewerStatus) interviewerStatus.innerText = "SESSION CONCLUDED";
                var camStatus = document.getElementById("cam-status-label");
                if (camStatus) camStatus.innerText = "FEED STOPPED";

                var liveActions = document.getElementById("live-call-actions");
                var endedActions = document.getElementById("ended-call-actions");
                if (liveActions) liveActions.style.display = "none";
                if (endedActions) endedActions.style.display = "flex";

                var answerBar = document.getElementById("ai-chat-input-bar");
                if (answerBar) answerBar.style.display = "none";

                if (res && res.success) {
                    appendBubble("Interviewer", res.durationFormatted || formatElapsed(elapsedSeconds), res.wrapUpMessage, "3px solid #08796e");
                    populateEvaluationModal(res);
                    openEvaluationModal();
                } else {
                    showLiveError((res && res.errorMessage) ? res.errorMessage : "Could not finalize evaluation.");
                }
            }).catch(function (err) {
                isRequestInFlight = false;
                setTyping(false);
                showLiveError("Error concluding interview: " + err.message);
            });
        }

        function populateEvaluationModal(res) {
            document.getElementById("eval-meta-line").innerText = res.sessionId + " • Duration: " + res.durationFormatted;
            document.getElementById("eval-mode-title").innerText = res.modeDisplay + " Report";
            document.getElementById("eval-overall-score").innerText = res.overallScore + "%";
            document.getElementById("eval-verdict").innerText = (res.verdict || "EVALUATED").toUpperCase();
            document.getElementById("eval-summary").innerText = res.executiveSummary || "";
            document.getElementById("eval-tech").innerText = res.technicalDepthScore + "%";
            document.getElementById("eval-star").innerText = res.starScore + "%";
            document.getElementById("eval-pace").innerText = res.paceWpm + " wpm";
            document.getElementById("eval-concepts").innerText = res.conceptsMatched + " / " + res.conceptsTotal;

            var sList = document.getElementById("eval-strengths");
            sList.innerHTML = "";
            (res.strengths || []).forEach(function (item) {
                var li = document.createElement("li");
                li.textContent = item;
                sList.appendChild(li);
            });

            var iList = document.getElementById("eval-improvements");
            iList.innerHTML = "";
            (res.improvements || []).forEach(function (item) {
                var li = document.createElement("li");
                li.textContent = item;
                iList.appendChild(li);
            });

            var reportLink = document.getElementById("lnkFullReportModal");
            if (reportLink && res.feedbackReportUrl) {
                reportLink.href = res.feedbackReportUrl;
            }
        }

        function openEvaluationModal() {
            var modal = document.getElementById("interviewEvaluationModal");
            if (modal) modal.classList.add("show");
        }

        function closeEvaluationModal() {
            var modal = document.getElementById("interviewEvaluationModal");
            if (modal) modal.classList.remove("show");
        }

        function restartInterviewSession() {
            window.location.href = "LiveInterview.aspx?mode=" + encodeURIComponent(initialMode) + "&role=" + encodeURIComponent(initialRole);
        }

        document.addEventListener("DOMContentLoaded", function () {
            var txtEl = document.getElementById("txtCandidateAnswer");
            if (txtEl) {
                txtEl.addEventListener("keydown", function (e) {
                    if (e.key === "Enter" && !e.shiftKey) {
                        e.preventDefault();
                        sendCandidateAnswer();
                    }
                });
            }
            initInterview();
        });
    </script>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="student-live-container">

        <asp:Panel ID="pnlApiMissingWarning" runat="server" Visible="false" CssClass="stu-alert error" style="margin-bottom:12px;">
            <strong>Google AI Studio API Key Missing:</strong> Add your free Gemini API key to <code>Web.config</code> (<code>GeminiApiKey</code>) or set the <code>GEMINI_API_KEY</code> environment variable to enable live AI interviewing.
        </asp:Panel>

        <!-- Live Stage Progress Bar -->
        <div class="live-stage-tracker">
            <div style="display:flex; align-items:center; gap:10px;">
                <span class="ai-engine-badge" id="stage-tracker-badge">
                    <span class="engine-pulse"></span>
                    <span>INITIALIZING GEMINI...</span>
                </span>
                <strong style="color:var(--stu-text); font-size:12px;">
                    <asp:Label ID="lblModeTitle" runat="server" Text="Technical Core &amp; Algorithmic Design" />
                </strong>
            </div>

            <div style="display:flex; align-items:center; gap:6px;" id="stage-progression-bar">
                <span class="stage-pill current">&bull; 1. Introduction</span>
                <span class="stage-pill">2. Core Depth</span>
                <span class="stage-pill">3. Trade-offs</span>
                <span class="stage-pill">4. Scenarios</span>
            </div>

            <div style="font-size:11px; font-weight:700; color:#64748b;" id="session-elapsed-timer">
                Elapsed: <strong style="color:var(--stu-text);">00:00</strong> / 45:00
            </div>
        </div>

        <div id="live-api-error" class="stu-alert error" style="display:none; margin-bottom:12px;"></div>

        <!-- Live Layout Grid -->
        <div class="student-live-grid">

            <!-- Left Pane: Video Feeds & Controls -->
            <div>
                <div class="student-video-stage">

                    <!-- AI Interviewer Feed -->
                    <div class="video-frame-card" id="interviewer-video-card">
                        <div class="video-status-overlay">
                            <span style="width:6px; height:6px; border-radius:50%; background:#ef4444; display:inline-block;"></span>
                            <span id="interviewer-status-label">AI INTERVIEWER LIVE</span>
                        </div>

                        <div style="text-align:center;">
                            <div style="width:72px; height:72px; border-radius:50%; background:linear-gradient(135deg, #08796e 0%, #14b8a6 100%); margin:0 auto 10px; display:grid; place-items:center; box-shadow:0 0 0 4px rgba(20,184,166,0.25);">
                                <svg viewBox="0 0 24 24" width="36" height="36" fill="none" stroke="#fff" stroke-width="1.8"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>
                            </div>
                            <div style="font-size:12px; font-weight:700; color:#f8fafc;">Dr. Sarah Chen</div>
                            <small style="color:#94a3b8; font-size:9.5px;"><asp:Label ID="lblInterviewerHeader" runat="server" Text="Google Gemini AI Interviewer" /></small>
                        </div>

                        <div class="video-name-tag">Interviewer: Dr. Sarah Chen</div>
                        <div class="speaking-pulse" id="interviewer-speaking-pulse" title="AI Interviewer voice" style="opacity:0.25;">
                            <span style="height:6px;"></span>
                            <span style="height:14px;"></span>
                            <span style="height:10px;"></span>
                            <span style="height:12px;"></span>
                        </div>
                    </div>

                    <!-- Candidate Feed (You) -->
                    <div class="video-frame-card" id="candidate-cam-display" style="position:relative; overflow:hidden;">
                        <video id="candidate-webcam-video" class="live-webcam-video" autoplay muted playsinline></video>

                        <div class="video-status-overlay" style="z-index:2;">
                            <span style="width:6px; height:6px; border-radius:50%; background:#10b981; display:inline-block;"></span>
                            <span id="cam-status-label">CAM OFF</span>
                        </div>

                        <div id="candidate-avatar-placeholder" style="text-align:center;">
                            <div style="width:72px; height:72px; border-radius:50%; background:#334155; margin:0 auto 10px; display:grid; place-items:center; border:2px solid #475569;">
                                <svg viewBox="0 0 24 24" width="36" height="36" fill="none" stroke="#94a3b8" stroke-width="1.8"><circle cx="12" cy="8" r="4"/><path d="M5 20a7 7 0 0 1 14 0"/></svg>
                            </div>
                            <div style="font-size:12px; font-weight:700; color:#f8fafc;">Candidate Self-View</div>
                            <small style="color:#94a3b8; font-size:9.5px;" id="mic-status-label">MIC ON</small>
                        </div>

                        <div class="video-name-tag" style="z-index:2;">You (Candidate)</div>
                    </div>

                </div>

                <!-- Controls Bar -->
                <div class="live-controls-bar">
                    <div style="display:flex; align-items:center; gap:10px;">
                        <button type="button" class="control-btn" onclick="toggleMic(this);" title="Mute/Unmute Mic" id="btnMic">
                            <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2"><path d="M12 1a3 3 0 0 0-3 3v8a3 3 0 0 0 6 0V4a3 3 0 0 0-3-3z"/><path d="M19 10v2a7 7 0 0 1-14 0v-2"/><line x1="12" y1="19" x2="12" y2="23"/><line x1="8" y1="23" x2="16" y2="23"/></svg>
                        </button>
                        <button type="button" class="control-btn muted" onclick="toggleCamera(this);" title="Toggle Webcam" id="btnCamera">
                            <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2"><path d="M23 7l-7 5 7 5V7z"/><rect x="1" y="5" width="15" height="14" rx="2" ry="2"/></svg>
                        </button>
                        <button type="button" class="control-btn" onclick="toggleSpeaker(this);" title="Mute/Unmute AI Voice" id="btnSpeaker">
                            <svg viewBox="0 0 24 24" width="16" height="16" fill="none" stroke="currentColor" stroke-width="2"><polygon points="11 5 6 9 2 9 2 15 6 15 11 19 11 5"/><path d="M19.07 4.93a10 10 0 0 1 0 14.14M15.54 8.46a5 5 0 0 1 0 7.07"/></svg>
                        </button>
                        <button type="button" id="btnVoiceMode" class="stu-btn-outline" onclick="toggleVoiceConversationMode();" style="padding:6px 12px; font-size:10.5px;">
                            &#127908; Start Audio Conversation
                        </button>
                        <span id="voice-listening-pill" class="voice-listening-pill">&#9679; Listening...</span>
                    </div>

                    <div id="live-call-actions" style="display:flex; align-items:center; gap:8px;">
                        <button type="button" class="btn-end-call" onclick="endInterviewSession();" id="btnEndCall" title="End interview and generate Gemini feedback">
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="2"><path d="M10.68 13.31a16 16 0 0 0 3.41 2.6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7 2 2 0 0 1 1.72 2v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.42 19.42 0 0 1-6-6 19.8 19.8 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91"/></svg>
                            <span>End Interview</span>
                        </button>
                    </div>

                    <div id="ended-call-actions" style="display:none; align-items:center; gap:8px;">
                        <span class="interview-concluded-badge">&#10003; Session Concluded</span>
                        <button type="button" class="btn-interview-summary" onclick="openEvaluationModal();">
                            <span>View Evaluation</span>
                        </button>
                        <a href="<%= ResolveUrl("~/Student/InterviewPrep.aspx") %>" class="stu-btn-outline" style="font-size:11px; padding:6px 12px; text-decoration:none;">
                            &larr; Exit to Studio
                        </a>
                    </div>
                </div>

                <!-- Candidate Scratch Notes Panel -->
                <div class="student-extracted-card" style="margin-top:14px;">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/></svg>
                            <span>Candidate Scratchpad &amp; Notes</span>
                        </h3>
                        <span style="font-size:9.5px; color:#64748b;">Included in final AI evaluation</span>
                    </div>
                    <asp:TextBox ID="txtCandidateNotes" runat="server" TextMode="MultiLine" Rows="4" CssClass="student-ide-editor" style="background:#f8fafc; color:#334155; border:1px solid #e2e8f0; border-radius:6px; min-height:80px;" placeholder="Jot down complexity calculations, pseudocode, or STAR points during your interview..." />
                </div>
            </div>

            <!-- Right Pane: Real-Time Scoring Metrics & Live Transcript -->
            <div style="display:flex; flex-direction:column; gap:14px;">

                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"/></svg>
                            <span>Live Evaluation Metrics</span>
                        </h3>
                        <span class="ai-engine-badge">Gemini Live</span>
                    </div>

                    <div style="display:grid; grid-template-columns:1fr 1fr; gap:10px;">
                        <div class="vocal-card">
                            <small>Technical Accuracy</small>
                            <strong id="metric-accuracy" style="color:#059669;">--</strong>
                        </div>
                        <div class="vocal-card">
                            <small>Speaking Pace</small>
                            <strong id="metric-pace" style="color:var(--stu-teal);">--</strong>
                        </div>
                        <div class="vocal-card">
                            <small>Key Concepts Matched</small>
                            <strong id="metric-concepts" style="color:#059669;">0 / 10</strong>
                        </div>
                        <div class="vocal-card">
                            <small>Clarity &amp; Delivery</small>
                            <strong id="metric-clarity" style="color:var(--stu-teal);">Ready</strong>
                        </div>
                    </div>
                </div>

                <!-- Live Conversation Transcript + Interactive Answer Box -->
                <div class="student-extracted-card">
                    <div class="student-extracted-card-header">
                        <h3>
                            <svg viewBox="0 0 24 24" width="14" height="14" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z"/></svg>
                            <span>Live Transcript &amp; Q&amp;A</span>
                        </h3>
                        <span style="font-size:9.5px; color:#10b981; font-weight:700;">&#9679; Student Ends Session</span>
                    </div>

                    <div class="student-transcript-panel" id="live-transcript-panel" style="min-height:240px; max-height:310px;"></div>

                    <div id="ai-typing-indicator" class="ai-typing-indicator">AI Interviewer is thinking...</div>

                    <div id="ai-chat-input-bar" class="ai-chat-input-bar">
                        <textarea id="txtCandidateAnswer" class="ai-chat-textarea" placeholder="Type your answer here (Press Enter to send, Shift+Enter for new line) or click Dictate to speak..."></textarea>
                        <div style="display:flex; flex-direction:column; gap:6px;">
                            <button type="button" class="stu-btn-outline" onclick="toggleVoiceInput();" style="padding:6px 10px; font-size:10.5px;">
                                &#127908; Dictate
                            </button>
                            <button type="button" class="stu-btn-primary" onclick="sendCandidateAnswer();" style="padding:7px 14px; font-size:11px;">
                                Send Answer &rarr;
                            </button>
                        </div>
                    </div>
                </div>

            </div>

        </div>

    </div>

    <!-- In-Interview AI Performance Evaluation Modal -->
    <div id="interviewEvaluationModal" class="interview-modal-backdrop">
        <div class="interview-modal-card">
            <button type="button" class="interview-modal-close" onclick="closeEvaluationModal();" title="Close">&times;</button>

            <div style="display:flex; align-items:center; gap:8px; margin-bottom:8px;">
                <span class="ai-engine-badge" style="background:#ecfdf5; color:#065f46; border-color:#a7f3d0;">
                    &#10003; GEMINI EVALUATION COMPLETE
                </span>
                <span id="eval-meta-line" style="font-size:11px; color:#64748b;">Session Report</span>
            </div>

            <div style="display:flex; justify-content:space-between; align-items:center; gap:16px; padding-bottom:16px; border-bottom:1px solid #e2e8f0; margin-bottom:18px;">
                <div>
                    <h2 id="eval-mode-title" style="font-size:18px; font-weight:800; margin:0 0 4px; color:var(--stu-text);">Simulation Report</h2>
                    <p style="margin:0; font-size:11.5px; color:#64748b;">Dr. Sarah Chen (Google Gemini AI) evaluated your transcript.</p>
                </div>
                <div style="width:74px; height:74px; border-radius:50%; background:linear-gradient(135deg, #08796e 0%, #14b8a6 100%); display:flex; flex-direction:column; align-items:center; justify-content:center; color:#fff;">
                    <strong id="eval-overall-score" style="font-size:18px; font-weight:800; line-height:1;">--%</strong>
                    <small id="eval-verdict" style="font-size:7.5px; font-weight:700; opacity:0.95; text-align:center;">VERDICT</small>
                </div>
            </div>

            <div style="background:#f0fdf9; border:1px solid #8fe3d2; border-radius:8px; padding:12px 14px; margin-bottom:16px;">
                <div style="font-size:11px; font-weight:700; color:var(--stu-teal); margin-bottom:4px;">Lead Evaluator Summary</div>
                <p id="eval-summary" style="margin:0; font-size:11px; color:#334155; line-height:1.5;"></p>
            </div>

            <div style="display:grid; grid-template-columns:repeat(4, 1fr); gap:10px; margin-bottom:18px;">
                <div class="vocal-card" style="border:1px solid #e2e8f0; background:#f8fafc;">
                    <small>Technical Depth</small>
                    <strong id="eval-tech" style="color:#059669; font-size:15px;">--%</strong>
                </div>
                <div class="vocal-card" style="border:1px solid #e2e8f0; background:#f8fafc;">
                    <small>STAR / Structure</small>
                    <strong id="eval-star" style="color:var(--stu-teal); font-size:15px;">--%</strong>
                </div>
                <div class="vocal-card" style="border:1px solid #e2e8f0; background:#f8fafc;">
                    <small>Speaking Pace</small>
                    <strong id="eval-pace" style="color:var(--stu-teal); font-size:15px;">-- wpm</strong>
                </div>
                <div class="vocal-card" style="border:1px solid #e2e8f0; background:#f8fafc;">
                    <small>Core Concepts</small>
                    <strong id="eval-concepts" style="color:#059669; font-size:15px;">-- / 10</strong>
                </div>
            </div>

            <div style="display:grid; grid-template-columns:1fr 1fr; gap:12px; margin-bottom:20px;">
                <div style="background:#f8fafc; border:1px solid #e2e8f0; border-radius:8px; padding:12px;">
                    <strong style="color:#059669; font-size:11px; display:block; margin-bottom:4px;">&#10003; Strengths</strong>
                    <ul id="eval-strengths" style="margin:0; padding-left:16px; font-size:10.5px; color:#475569; line-height:1.5;"></ul>
                </div>
                <div style="background:#f8fafc; border:1px solid #e2e8f0; border-radius:8px; padding:12px;">
                    <strong style="color:#d97706; font-size:11px; display:block; margin-bottom:4px;">&#9888; Areas to Improve</strong>
                    <ul id="eval-improvements" style="margin:0; padding-left:16px; font-size:10.5px; color:#475569; line-height:1.5;"></ul>
                </div>
            </div>

            <div style="display:flex; justify-content:space-between; align-items:center; padding-top:14px; border-top:1px solid #f1f2f8; flex-wrap:wrap; gap:10px;">
                <button type="button" class="stu-btn-outline" onclick="closeEvaluationModal();" style="font-size:11px; padding:7px 14px;">Review Transcript</button>
                <div style="display:flex; align-items:center; gap:8px;">
                    <button type="button" class="btn-interview-restart" onclick="restartInterviewSession();">&#8635; New Interview</button>
                    <a id="lnkFullReportModal" href="<%= ResolveUrl("~/Student/InterviewFeedback.aspx") %>" class="stu-btn-primary" style="font-size:11px; padding:7px 16px; text-decoration:none;">
                        Open Full Feedback Report &rarr;
                    </a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
