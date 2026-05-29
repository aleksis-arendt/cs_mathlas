---
title: Lagrange Variation Method
description: Variation of parameters for nonhomogeneous linear ordinary differential equations.
---

# Lagrange Variation Method

For a second-order nonhomogeneous linear ODE

$$
y''+p(x)y'+q(x)y=g(x),
$$

suppose \(y_1,y_2\) form a fundamental system for the homogeneous equation. The Lagrange variation method looks for a particular solution of the form

$$
y_p=u_1(x)y_1(x)+u_2(x)y_2(x).
$$

With the auxiliary condition

$$
u_1'y_1+u_2'y_2=0,
$$

one obtains

$$
u_1'=-\frac{y_2g}{W},\qquad
u_2'=\frac{y_1g}{W},
$$

where

$$
W=y_1y_2'-y_1'y_2.
$$

Thus a particular solution is

$$
y_p=-y_1\int\frac{y_2g}{W}\,dx+y_2\int\frac{y_1g}{W}\,dx.
$$

The general solution is \(y=c_1y_1+c_2y_2+y_p\).
