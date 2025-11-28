<script>
    import ChatBox from '../lib/ChatBox.svelte';
</script>

<main>
    <ChatBox />
</main>

<style>
    :global(*) {
        box-sizing: border-box;
    }

    :global(body) {
        margin: 0;
        font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen,
            Ubuntu, Cantarell, 'Open Sans', 'Helvetica Neue', sans-serif;
        background: #f5f5f5;
    }

    main {
        padding: 20px;
        min-height: 100vh;
    }
</style>