# Keyword Polybius Cipher (C#)

A C# implementation of a keyword-based Polybius Cipher encryption system.

This project implements a custom Polybius encryption algorithm where a 6x6 matrix is generated from a user-defined keyword. The generated matrix is then used to encrypt and decrypt text data.

## About the Project

The program creates a unique encryption matrix based on a keyword.

The process works as follows:

1. The user provides a keyword.
2. Duplicate characters are removed from the keyword.
3. The remaining characters are added from the predefined alphabet.
4. A 6x6 encryption matrix is generated.
5. Each character receives a row and column position.
6. Text can be encrypted into an integer array and later decrypted back to the original message.

## Features

* Keyword-based encryption matrix generation
* 6x6 two-dimensional character array
* Text encryption
* Text decryption
* Encrypted data storage using `int[]`
* Support for different keywords
* Console-based testing

## Example

Keyword:

```
HALLO
```

Generated matrix:

```
H A L O B C
D E F G I J
K M N P Q R
S T U V W X
Y Z 1 2 3 4
5 6 7 8 9
```

Example encryption:

```
G -> row 1, column 3
```

Encrypted:

```
13
```

The encrypted values are stored inside an integer array.

Decryption reverses the process:

```
13 -> row 1, column 3 -> G
```

## Technologies Used

* C#
* .NET
* Object-Oriented Programming
* Two-dimensional arrays
* Arrays and collections

## Project Structure

```
PolybiusCipher
│
├── PolybiusCipher.cs
│   ├── CreateMatrix()
│   ├── Encrypt()
│   ├── Decrypt()
│   └── Character handling
│
└── Program.cs
    └── User input and testing
```

## Purpose

The purpose of this project was to implement a complete encryption and decryption process and improve understanding of:

* classes and objects in C#
* constructors
* multidimensional arrays
* algorithm design
* data transformation

## Testing

The program was tested with different keywords and long text inputs to verify that:

* encryption produces valid integer arrays
* decryption restores the original text
* generated matrices work correctly with different keywords

---

Created as a C# learning project.
