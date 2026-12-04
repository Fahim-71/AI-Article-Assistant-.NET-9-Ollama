const messages = document.querySelector("#messages");
const prompt = document.querySelector("#prompt");
const form = document.querySelector("#chatForm");
const articles = document.querySelector("#articles");
const history = [];

function addMessage(text, type) {
  const element = document.createElement("div");
  element.className = `message ${type}`;
  element.textContent = text;
  messages.append(element);
  messages.scrollTop = messages.scrollHeight;
  return element;
}

async function loadArticles() {
  articles.replaceChildren();
  const response = await fetch("/api/articles");
  const names = await response.json();
  names.forEach(name => {
    const button = document.createElement("button");
    button.textContent = name;
    button.onclick = () => analyzeArticle(name);
    articles.append(button);
  });
}

async function analyzeArticle(name) {
  addMessage(`Analyzing ${name}...`, "assistant");
  const response = await fetch(`/api/articles/${encodeURIComponent(name)}`);
  if (!response.ok) {
    addMessage("Could not analyze the article.", "assistant");
    return;
  }
  const result = await response.json();
  addMessage(`${result.title}\n\n${result.summary}\n\nTags: ${result.tags.join(", ")}`, "analysis");
}

form.addEventListener("submit", async event => {
  event.preventDefault();
  const button = form.querySelector("button");
  const message = prompt.value.trim();
  if (!message) return;

  prompt.value = "";
  button.disabled = true;
  addMessage(message, "user");
  const responseElement = addMessage("Thinking...", "assistant");

  try {
    const response = await fetch("/api/chat", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ message, history })
    });
    const result = await response.json();
    if (!response.ok) throw new Error(result.error || "Request failed.");
    responseElement.textContent = result.response;
    history.push({ role: "user", content: message });
    history.push({ role: "assistant", content: result.response });
  } catch (error) {
    responseElement.textContent = error.message;
  } finally {
    button.disabled = false;
    prompt.focus();
  }
});

document.querySelector("#refreshArticles").onclick = loadArticles;
loadArticles();
