<section id="about">
    <h2>About Shadow Archive Suite</h2>

    <p>
        <strong>Shadow Archive Suite</strong> is a Windows desktop application developed in C# using the
        .NET platform to provide a streamlined workflow for securely protecting files.
        The application combines compression and strong password-based encryption into a
        single archive format, allowing users to safely store and transfer their important data.
    </p>

    <p>
        Each archive is generated using a unique cryptographic salt and initialization vector,
        while the encryption key is derived from the user password through PBKDF2,
        helping protect the archive against password guessing attacks.
        Before encryption, data is compressed to reduce archive size and improve storage efficiency.
    </p>

    <p>
        Shadow Archive Suite was designed with performance, simplicity, and reliability in mind.
        The application processes files through streaming operations, making it capable of handling
        both small and large files while minimizing memory usage.
    </p>
</section>

<section id="features">
    <h2>Key Features</h2>

    <ul>
        <li>🔐 Strong AES-256 password-based encryption.</li>
        <li>📦 Built-in GZip compression before encryption.</li>
        <li>⚡ Fast streaming engine for efficient processing.</li>
        <li>📁 Preserves original filename inside the encrypted archive.</li>
        <li>🖥️ Built using C# and .NET 9.</li>
        <li>💾 Lightweight self-contained Windows executable.</li>
        <li>🔑 PBKDF2 key derivation with configurable password.</li>
        <li>📂 Custom archive format (.Shadow).</li>
    </ul>
</section>

<section id="usage">
    <h2>How to Use</h2>

    <ol>
        <li>Launch the Builder application.</li>
        <li>Select the file you want to archive.</li>
        <li>Enter a strong password.</li>
        <li>The application generates a secure <strong>.Shadow</strong> archive.</li>
        <li>To restore the file, open the Unlocker application.</li>
        <li>Select the generated archive.</li>
        <li>Enter the same password used during archive creation.</li>
        <li>The original file will be restored.</li>
    </ol>
</section>

<section id="technical">
    <h2>Technical Information</h2>

    <table>
        <tr>
            <td>Programming Language</td>
            <td>C#</td>
        </tr>

        <tr>
            <td>Framework</td>
            <td>.NET 9</td>
        </tr>

        <tr>
            <td>Encryption</td>
            <td>AES-256 (CBC)</td>
        </tr>

        <tr>
            <td>Compression</td>
            <td>GZip</td>
        </tr>

        <tr>
            <td>Key Derivation</td>
            <td>PBKDF2 (50,000 iterations)</td>
        </tr>

        <tr>
            <td>Platform</td>
            <td>Windows x64</td>
        </tr>

        <tr>
            <td>Archive Extension</td>
            <td>.Shadow</td>
        </tr>
    </table>
</section>

<section id="why">
    <h2>Why Shadow Archive Suite?</h2>

    <p>
        Shadow Archive Suite focuses on delivering a clean and straightforward experience for
        creating encrypted archives. By combining modern cryptographic techniques with an
        intuitive workflow, it enables users to protect confidential files while keeping the
        archive creation and restoration process simple and efficient.
    </p>
</section>
