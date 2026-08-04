<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">

<title>Hell Locker | Secure File Protection</title>

<style>

*{
    margin:0;
    padding:0;
    box-sizing:border-box;
    font-family: "Segoe UI", sans-serif;
}

body{
    background:#050505;
    color:#fff;
    overflow-x:hidden;
}


/* Background */

body::before{
    content:"";
    position:fixed;
    width:500px;
    height:500px;
    background:#ff003c;
    filter:blur(180px);
    opacity:.15;
    top:-100px;
    left:-100px;
    z-index:-1;
}

body::after{
    content:"";
    position:fixed;
    width:500px;
    height:500px;
    background:#7000ff;
    filter:blur(180px);
    opacity:.15;
    bottom:-100px;
    right:-100px;
    z-index:-1;
}



/* Hero */

.hero{
    min-height:100vh;
    display:flex;
    justify-content:center;
    align-items:center;
    text-align:center;
    padding:40px;
}


.hero h1{

    font-size:80px;
    letter-spacing:8px;

    background:linear-gradient(
        90deg,
        #ff003c,
        #ff9900,
        #fff
    );

    -webkit-background-clip:text;
    color:transparent;

}


.hero p{

    max-width:850px;
    margin:30px auto;

    font-size:20px;
    color:#aaa;
    line-height:1.8;

}


.badges span{

    display:inline-block;
    padding:10px 20px;
    margin:8px;

    border:1px solid #333;
    border-radius:30px;

    background:#111;

    color:#ff5555;

}




/* Sections */

section{

    max-width:1200px;
    margin:auto;
    padding:80px 30px;

}


.title{

    text-align:center;
    font-size:45px;
    margin-bottom:40px;

}



/* Cards */


.cards{

    display:grid;
    grid-template-columns:
    repeat(auto-fit,minmax(250px,1fr));

    gap:25px;

}


.card{

    background:
    linear-gradient(
    145deg,
    #111,
    #080808
    );

    padding:30px;

    border-radius:20px;

    border:1px solid #222;

    transition:.4s;

}


.card:hover{

    transform:translateY(-10px);

    border-color:#ff003c;

    box-shadow:
    0 0 30px #ff003c40;

}


.card h3{

    color:#ff4444;
    margin-bottom:15px;

}


.card p{

    color:#aaa;
    line-height:1.7;

}




/* Workflow */


.steps{

display:flex;
flex-wrap:wrap;
justify-content:center;
gap:20px;

}


.step{

background:#101010;

padding:25px;

width:250px;

border-radius:15px;

border:1px solid #222;

text-align:center;

}


.step b{

display:block;

font-size:40px;

color:#ff003c;

margin-bottom:10px;

}





/* Table */


table{

width:100%;
border-collapse:collapse;

background:#0d0d0d;

border-radius:20px;

overflow:hidden;

}


td{

padding:20px;

border-bottom:1px solid #222;

}


td:first-child{

color:#ff5555;
font-weight:bold;

}



/* Code box */


.code{

background:#000;

padding:25px;

border-radius:15px;

border:1px solid #333;

color:#ff6666;

font-family:monospace;

font-size:18px;

}




/* Footer */


footer{

text-align:center;

padding:40px;

color:#777;

border-top:1px solid #222;

}



@media(max-width:700px){

.hero h1{

font-size:45px;

}

.title{

font-size:35px;

}

}


</style>

</head>


<body>



<div class="hero">

<div>

<h1>HELL LOCKER</h1>


<p>
A modern Windows file protection and archive system built with
C# and .NET 9. Combining encryption, compression and custom archive
technology into one powerful workflow.
</p>


<div class="badges">

<span>C#</span>
<span>.NET 9</span>
<span>AES-256</span>
<span>Windows x64</span>
<span>.Shadow Format</span>

</div>


</div>

</div>




<section>

<h2 class="title">
About Hell Locker
</h2>


<p style="color:#aaa;font-size:20px;line-height:2;text-align:center">

Hell Locker is a desktop security application designed to transform
normal files into protected encrypted archives.
The project focuses on secure file packaging, efficient processing,
and a simple restoration workflow.

Built completely with C# and .NET,
Hell Locker provides a lightweight solution for managing protected
file containers through a custom archive format.

</p>


</section>





<section>


<h2 class="title">
Core Features
</h2>


<div class="cards">


<div class="card">

<h3>🔐 Encryption</h3>

<p>
Uses AES based encryption with password derived keys
to protect stored file data.
</p>

</div>



<div class="card">

<h3>📦 Compression</h3>

<p>
Integrated GZip compression reduces archive size before
the encryption process.
</p>

</div>



<div class="card">

<h3>⚡ Performance</h3>

<p>
Streaming based processing allows efficient handling of
different file sizes.
</p>

</div>



<div class="card">

<h3>📁 Custom Format</h3>

<p>
Creates a dedicated .Shadow archive container
for protected files.
</p>

</div>


</div>


</section>





<section>


<h2 class="title">
How It Works
</h2>



<div class="steps">


<div class="step">

<b>01</b>

Select File

</div>


<div class="step">

<b>02</b>

Enter Password

</div>


<div class="step">

<b>03</b>

Create .Shadow Archive

</div>


<div class="step">

<b>04</b>

Restore When Needed

</div>


</div>


</section>







<section>


<h2 class="title">
Technical Details
</h2>


<table>


<tr>
<td>Language</td>
<td>C#</td>
</tr>


<tr>
<td>Framework</td>
<td>.NET 9</td>
</tr>


<tr>
<td>Encryption</td>
<td>AES-256 CBC</td>
</tr>


<tr>
<td>Key Derivation</td>
<td>PBKDF2</td>
</tr>


<tr>
<td>Compression</td>
<td>GZip</td>
</tr>


<tr>
<td>Platform</td>
<td>Windows x64</td>
</tr>


<tr>
<td>Archive</td>
<td>.Shadow</td>
</tr>



</table>


</section>






<section>


<h2 class="title">
Archive Structure
</h2>


<div class="code">


HEADER<br>
↓<br>
Cryptographic Parameters<br>
↓<br>
Encrypted Metadata<br>
↓<br>
Compressed File Data<br>
↓<br>
Archive Information


</div>


</section>






<footer>

Hell Locker © 2026

<br>

Built with C# • .NET 9 • Secure Archive Technology

</footer>



</body>
</html>
