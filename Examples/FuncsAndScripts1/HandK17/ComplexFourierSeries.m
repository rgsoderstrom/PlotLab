
%
% ComplexFourierSeries
%
%  	- implement complex form of Fourier series
%  	  - H&K section 17.2 equation 1

function [coefs] = ComplexFourierSeries (signal, t, numbHarmonics)


% derived constants
dt = t (2) - t (1);
T  = t (end) - t (1);
f0 = 1 / T;

coefs = zeros (1, numbHarmonics + 1);

K = 0 : numbHarmonics;

for k = K,
	arg = k * 2 * pi * f0 * t;
	sinusoid  = cos (arg) - j * sin (arg);
	integrand = signal .* sinusoid;

	coefs (k+1) = (1 / T) * NumericalIntegration1 (integrand, dt);

	% coef = (1 / T) * NumericalIntegration1 (integrand, dt);
	% coefs (k+1) = coef;
end

