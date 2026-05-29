---
title: Compactness
description: A first compactness note for analysis students.
---

# Compactness

Compactness is the principle that a space has enough finiteness hidden inside it for infinite arguments to be controlled.

## Core idea

In $\mathbb{R}$, the interval $[a,b]$ is compact. This means every open cover of $[a,b]$ has a finite subcover.

Equivalently, every sequence in $[a,b]$ has a convergent subsequence whose limit still lies in $[a,b]$.

## Why it matters

Compactness turns local information into global information. It is one of the main reasons continuous functions on closed bounded intervals behave well.

## Theorem

If $f:[a,b]\to\mathbb{R}$ is continuous, then $f$ attains a maximum and a minimum.

## Proof architecture

1. Use boundedness to trap the range.
2. Take a sequence approaching the supremum or infimum.
3. Extract a convergent subsequence from the domain.
4. Use continuity to pass the limit through $f$.

## Exercises

1. Prove that $(0,1)$ is not compact.
2. Show that a finite union of compact subsets of $\mathbb{R}$ is compact.
3. Find where $f(x)=x(1-x)$ attains its maximum on $[0,1]$.
