---
title: Change of basis
description: A sample Linear Algebra page for Mathlas.
---

# Change of basis

Let $\beta_1=(u_1,\ldots,u_n)$ and $\beta_2=(v_1,\ldots,v_n)$ be two bases of a finite-dimensional vector space.

If $B_1$ and $B_2$ are the matrices whose columns are the basis vectors written in the standard basis, then the change-of-coordinates matrix from $\beta_1$ to $\beta_2$ is

$$
P_{\beta_2\leftarrow\beta_1}=B_2^{-1}B_1.
$$

It satisfies

$$
[x]_{\beta_2}=P_{\beta_2\leftarrow\beta_1}[x]_{\beta_1}.
$$

## Warning

The arrow means coordinate input and output, not a physical movement of the vector itself.
