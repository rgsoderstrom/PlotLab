
%
% TrigFourierSeries
%
%  	- implement trigonometric form of Fourier series
%  	  - H&K section 17.2 equation 1

function [a0, a, b] = TrigFourierSeries (signal, t, numbHarmonics)

harmonics = 1 : numbHarmonics;

% derived constants
dt = t (2) - t (1);
T  = t (end) - t (1);
f0 = 1 / T;

% DC component
a0 = (1/T) * NumericalIntegration1 (signal, dt);

% AC components
a = []; % cos coefficients
b = []; % sin    "

for k = harmonics,
	w  = cos (k * 2 * pi * f0 * t);
	v  = signal .* w;
	ak = (2 / T) * NumericalIntegration1 (v, dt);
	a  = [a ak];
end

for k = harmonics,
	w = sin (k * 2 * pi * f0 * t);
	v = signal .* w;
	bk = (2 / T) * NumericalIntegration1 (v, dt);
	b = [b bk];
end
