<script>
    let messages = [];
    let inputMessage = '';
    let isLoading = false;
    let apiBaseUrl = 'https://localhost:7001'; // Change this to your API URL

    const exampleCommands = [
        'Create a document titled Business proposal',
        'List all documents',
        'Get document with id 1',
        'Delete document titled Old Report',
        'Update document id 2 with new title Updated Report',
    ];

    async function sendMessage() {
        if (!inputMessage.trim() || isLoading) return;

        const userMessage = inputMessage.trim();
        inputMessage = '';

        // Add user message to chat
        messages = [...messages, { type: 'user', content: userMessage }];

        isLoading = true;

        try {
            const response = await fetch(`${apiBaseUrl}/api/chatagent?message=${userMessage}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const result = await response.json();

            // Add bot response
            messages = [...messages, { 
                type: 'bot', 
                content: result.message,
                action: result.action,
                data: result.data,
                url: result.url,
                success: result.success
            }];

            // Handle actions
            handleAction(result);

        } catch (error) {
            messages = [...messages, { 
                type: 'bot', 
                content: `Error: ${error.message}`,
                success: false
            }];
        } finally {
            isLoading = false;
        }
    }

    function handleAction(result) {
        switch (result.action) {
            case 'redirect':
                // Show redirect option instead of auto-redirecting during testing
                console.log('Redirect to:', result.url);
                break;
            case 'display':
                console.log('Display data:', result.data);
                break;
            case 'error':
                console.error('Error:', result.message);
                break;
        }
    }

    function handleKeydown(event) {
        if (event.key === 'Enter' && !event.shiftKey) {
            event.preventDefault();
            sendMessage();
        }
    }

    function useExample(command) {
        inputMessage = command;
    }

    function clearChat() {
        messages = [];
    }
</script>

<div class="chat-container">
    <div class="chat-header">
        <h2>DWP Chat Agent</h2>
        <button class="clear-btn" on:click={clearChat}>Clear Chat</button>
    </div>

    <div class="examples-section">
        <p>Try these commands:</p>
        <div class="examples">
            {#each exampleCommands as command}
                <button class="example-btn" on:click={() => useExample(command)}>
                    {command}
                </button>
            {/each}
        </div>
    </div>

    <div class="chat-messages">
        {#if messages.length === 0}
            <div class="empty-state">
                <p>👋 Hi! I can help you manage documents.</p>
                <p>Try saying "Create a document titled My First Doc"</p>
            </div>
        {/if}

        {#each messages as message}
            <div class="message {message.type}">
                <div class="message-avatar">
                    {message.type === 'user' ? '👤' : '🤖'}
                </div>
                <div class="message-content">
                    <p>{message.content}</p>
                    
                    {#if message.type === 'bot' && message.action === 'redirect' && message.url}
                        <a href={message.url} class="redirect-link">
                            📄 Open: {message.url}
                        </a>
                    {/if}

                    {#if message.type === 'bot' && message.data}
                        <details class="data-details">
                            <summary>View Data</summary>
                            <pre>{JSON.stringify(message.data, null, 2)}</pre>
                        </details>
                    {/if}

                    {#if message.type === 'bot'}
                        <span class="status-badge {message.success ? 'success' : 'error'}">
                            {message.success ? '✓ Success' : '✗ Failed'}
                        </span>
                    {/if}
                </div>
            </div>
        {/each}

        {#if isLoading}
            <div class="message bot">
                <div class="message-avatar">🤖</div>
                <div class="message-content">
                    <div class="typing-indicator">
                        <span></span>
                        <span></span>
                        <span></span>
                    </div>
                </div>
            </div>
        {/if}
    </div>

    <div class="chat-input-container">
        <input
            type="text"
            bind:value={inputMessage}
            on:keydown={handleKeydown}
            placeholder="Type a command... (e.g., 'create a document titled Report')"
            disabled={isLoading}
        />
        <button 
            class="send-btn" 
            on:click={sendMessage} 
            disabled={isLoading || !inputMessage.trim()}
        >
            {isLoading ? '...' : 'Send'}
        </button>
    </div>

    <div class="api-config">
        <label>
            API URL:
            <input type="text" bind:value={apiBaseUrl} placeholder="https://localhost:7001" />
        </label>
    </div>
</div>

<style>
    .chat-container {
        max-width: 700px;
        margin: 0 auto;
        border: 1px solid #e0e0e0;
        border-radius: 12px;
        overflow: hidden;
        display: flex;
        flex-direction: column;
        height: 90vh;
        max-height: 800px;
        background: #fff;
        box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
    }

    .chat-header {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        color: white;
        padding: 16px 20px;
        display: flex;
        justify-content: space-between;
        align-items: center;
    }

    .chat-header h2 {
        margin: 0;
        font-size: 1.2rem;
    }

    .clear-btn {
        background: rgba(255, 255, 255, 0.2);
        border: none;
        color: white;
        padding: 8px 12px;
        border-radius: 6px;
        cursor: pointer;
        font-size: 0.85rem;
    }

    .clear-btn:hover {
        background: rgba(255, 255, 255, 0.3);
    }

    .examples-section {
        padding: 12px 16px;
        background: #f8f9fa;
        border-bottom: 1px solid #e0e0e0;
    }

    .examples-section p {
        margin: 0 0 8px 0;
        font-size: 0.85rem;
        color: #666;
    }

    .examples {
        display: flex;
        flex-wrap: wrap;
        gap: 6px;
    }

    .example-btn {
        background: #fff;
        border: 1px solid #ddd;
        padding: 6px 10px;
        border-radius: 16px;
        font-size: 0.75rem;
        cursor: pointer;
        color: #555;
        transition: all 0.2s;
    }

    .example-btn:hover {
        background: #667eea;
        color: white;
        border-color: #667eea;
    }

    .chat-messages {
        flex: 1;
        overflow-y: auto;
        padding: 16px;
        display: flex;
        flex-direction: column;
        gap: 12px;
    }

    .empty-state {
        text-align: center;
        color: #888;
        margin-top: 40px;
    }

    .empty-state p {
        margin: 8px 0;
    }

    .message {
        display: flex;
        gap: 10px;
        animation: fadeIn 0.3s ease;
    }

    @keyframes fadeIn {
        from { opacity: 0; transform: translateY(10px); }
        to { opacity: 1; transform: translateY(0); }
    }

    .message.user {
        flex-direction: row-reverse;
    }

    .message-avatar {
        width: 36px;
        height: 36px;
        border-radius: 50%;
        background: #f0f0f0;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.2rem;
        flex-shrink: 0;
    }

    .message.user .message-avatar {
        background: #667eea;
    }

    .message-content {
        max-width: 75%;
        padding: 12px 16px;
        border-radius: 16px;
        background: #f0f0f0;
    }

    .message.user .message-content {
        background: #667eea;
        color: white;
        border-bottom-right-radius: 4px;
    }

    .message.bot .message-content {
        border-bottom-left-radius: 4px;
    }

    .message-content p {
        margin: 0 0 8px 0;
    }

    .message-content p:last-child {
        margin-bottom: 0;
    }

    .redirect-link {
        display: inline-block;
        margin-top: 8px;
        padding: 6px 12px;
        background: #e8f4fd;
        color: #1a73e8;
        text-decoration: none;
        border-radius: 6px;
        font-size: 0.85rem;
    }

    .redirect-link:hover {
        background: #d2e8fc;
    }

    .data-details {
        margin-top: 8px;
        font-size: 0.85rem;
    }

    .data-details summary {
        cursor: pointer;
        color: #666;
    }

    .data-details pre {
        background: #fff;
        padding: 10px;
        border-radius: 6px;
        overflow-x: auto;
        font-size: 0.8rem;
        margin-top: 8px;
        border: 1px solid #e0e0e0;
    }

    .status-badge {
        display: inline-block;
        margin-top: 8px;
        padding: 4px 8px;
        border-radius: 4px;
        font-size: 0.75rem;
    }

    .status-badge.success {
        background: #d4edda;
        color: #155724;
    }

    .status-badge.error {
        background: #f8d7da;
        color: #721c24;
    }

    .typing-indicator {
        display: flex;
        gap: 4px;
        padding: 4px 0;
    }

    .typing-indicator span {
        width: 8px;
        height: 8px;
        background: #888;
        border-radius: 50%;
        animation: bounce 1.4s infinite ease-in-out;
    }

    .typing-indicator span:nth-child(1) { animation-delay: -0.32s; }
    .typing-indicator span:nth-child(2) { animation-delay: -0.16s; }

    @keyframes bounce {
        0%, 80%, 100% { transform: scale(0); }
        40% { transform: scale(1); }
    }

    .chat-input-container {
        display: flex;
        gap: 10px;
        padding: 16px;
        border-top: 1px solid #e0e0e0;
        background: #fff;
    }

    .chat-input-container input {
        flex: 1;
        padding: 12px 16px;
        border: 1px solid #ddd;
        border-radius: 24px;
        font-size: 1rem;
        outline: none;
        transition: border-color 0.2s;
    }

    .chat-input-container input:focus {
        border-color: #667eea;
    }

    .send-btn {
        background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        color: white;
        border: none;
        padding: 12px 24px;
        border-radius: 24px;
        cursor: pointer;
        font-size: 1rem;
        font-weight: 500;
        transition: opacity 0.2s;
    }

    .send-btn:hover:not(:disabled) {
        opacity: 0.9;
    }

    .send-btn:disabled {
        opacity: 0.5;
        cursor: not-allowed;
    }

    .api-config {
        padding: 12px 16px;
        background: #f8f9fa;
        border-top: 1px solid #e0e0e0;
    }

    .api-config label {
        display: flex;
        align-items: center;
        gap: 10px;
        font-size: 0.85rem;
        color: #666;
    }

    .api-config input {
        flex: 1;
        padding: 8px 12px;
        border: 1px solid #ddd;
        border-radius: 6px;
        font-size: 0.85rem;
    }
</style>