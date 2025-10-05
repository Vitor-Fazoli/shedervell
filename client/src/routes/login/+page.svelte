<script lang="ts">
	import { login } from '$lib/api/auth';
	import { goto } from '$app/navigation';
	import { page } from '$app/stores';

	let credential = '';
	let password = '';
	let errorMessage = '';
	let isLoading = false;
	let successMessage = '';

	// Check if user just registered
	$: {
		if ($page.url.searchParams.get('registered')) {
			successMessage = 'Registration successful! Please login.';
		}
	}

	async function handleLogin(event: Event) {
		event.preventDefault();
		errorMessage = '';
		isLoading = true;

		try {
			await login(credential, password);
			goto('/'); // Redirect to home after login
		} catch (error) {
			if (error instanceof Error) {
				errorMessage = error.message;
			} else {
				errorMessage = 'Invalid credentials';
			}
		} finally {
			isLoading = false;
		}
	}
</script>

<div class="flex h-screen w-screen flex-col items-center justify-center gap-5 bg-black text-white">
	<div class="flex flex-col items-center justify-center gap-5">
		<h1 class="text-xl">Welcome back, warrior.</h1>

		{#if successMessage}
			<div class="rounded bg-green-600 p-2 text-sm text-white">
				{successMessage}
			</div>
		{/if}

		{#if errorMessage}
			<div class="rounded bg-red-600 p-2 text-sm text-white">
				{errorMessage}
			</div>
		{/if}

		<form class="m-0 flex flex-col gap-2 p-0" on:submit={handleLogin}>
			<p class="text-xs">Email or Username</p>
			<input
				class="border-primary h-8 border pl-2 text-black"
				type="text"
				name="credential"
				required
				bind:value={credential}
				disabled={isLoading}
			/>
			<p class="text-xs">Password</p>
			<input
				class="border-primary h-8 border pl-2 text-black"
				type="password"
				name="password"
				required
				bind:value={password}
				disabled={isLoading}
			/>
			<button
				class="text-primary border-primary cursor-pointer border p-2 duration-150 hover:border-white hover:bg-white hover:text-black disabled:cursor-not-allowed disabled:opacity-50"
				type="submit"
				disabled={isLoading}
			>
				{isLoading ? 'Logging in...' : 'Login'}
			</button>
		</form>

		<a href="/register" class="text-sm text-gray-400 hover:text-white">
			Don't have an account? Register here
		</a>
	</div>
</div>
