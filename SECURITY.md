# Security

## Reporting

Please open a private security advisory on GitHub rather than a public issue if you find a vulnerability.

## API keys

The optional cloud feature is a **personal-testing convenience**. The key is stored in Android `PlayerPrefs`, which is not a secure secret store. Do not ship a build that contains your own API key, and do not ask users to share keys.

For a production deployment, put the model call behind your own backend:

1. Authenticate the app with a short-lived token.
2. Rate-limit and log only metadata.
3. Keep the upstream provider key on the server.
4. Apply content and safety filters to generated text.

## Audio and child data

The default app never uploads audio. If you fork it to add telemetry or cloud audio, you must update the privacy policy and obtain appropriate consent. Avoid collecting identifiable child data.