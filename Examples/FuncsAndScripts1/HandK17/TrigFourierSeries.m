
%
% TrigFourierSeries - trigonometric form of Fourier series
%				    - H&K section 17.2 equation 1
%

function [a0, a, b] = TrigFourierSeries (signal, t, K)

dt = t (2) - t (1);
T = t (end) - t (1);
f0 = 1 / T;


% DC component
a0 = (1/T) * NumericalIntegration1 (signal, dt);

a = zeros (1, K); % cos coefficients
b = zeros (1, K); % sin    "


for k = (1:K),
	w = cos (k * 2 * pi * f0 * t);
	v = signal .* w;
	a (k) = (2 / T) * NumericalIntegration1 (v, dt);
end

for k = (1:K),
	w = sin (k * 2 * pi * f0 * t);
	v = signal .* w;
	b (k) = (2 / T) * NumericalIntegration1 (v, dt);
end
