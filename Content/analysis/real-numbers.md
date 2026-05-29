---
title: Real numbers
description: A sample Analysis page for Mathlas.
---

# Real numbers

This page is a sample of how an Analysis note can be structured.

## Motivation

Calculus needs a number system where increasing bounded sequences converge. This property is not true in $\mathbb{Q}$, so we work in $\mathbb{R}$.

<TheoremBox title="(Least upper bound property)">
Every non-empty subset $S\subset \mathbb{R}$ that is bounded above has a least upper bound.
</TheoremBox>

## Example

Let

$$
S=\{x\in\mathbb{R}:x^2<2\}.
$$

Then $S$ is bounded above and

$$
\sup S=\sqrt{2}.
$$

## Proof architecture

1. Define the relevant order property.
2. Prove upper boundedness.
3. Identify the candidate supremum.
4. Prove both upper-bound and leastness conditions.

## Exercises

1. Prove that $\sup(0,1)=1$.
2. Prove that $\mathbb{Q}$ does not satisfy the least upper bound property.
3. Show that every monotone increasing bounded sequence in $\mathbb{R}$ converges.
