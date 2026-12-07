
%
% TrigFourierSeriesDriver 
%
%   test driver for trigonometric Fourier series function
%

T = 0.4; % time for 1 period
f0 = 1 / T;

N = 257;
t = linspace (0, T, N);
dt = t (2) - t (1);

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% % ramp
% rampLength = length (t) / 2;
% signal = linspace (0, 1, rampLength);

% padLength = length (t) - length (signal);
% signal    = [signal (zeros (1, padLength))];

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% rectified sinusoid

signal = cos (2 * pi * f0 * t);

for n = 1:length (signal)
	if signal (n) < 0,
		signal (n) = 0;
	end
end

%%%%%%%%%%%%%%%%%%%%%%%%%%%

clf ; plot (t, signal, 'r') ; hold on

% K is the number of harmonics to calculate
% harmonics = [1 : K]

K = 5; 
[a0, a, b] = TrigFourierSeries (signal, t, K);

%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%

% Reconstruct input by adding harmonics, weighted by
% the returned coefficients

reconstructed = a0 * ones (1, length (t));
harmonics = 1 : K;

get = 1;

for k = harmonics,
	v = a (get) * cos (k * 2 * pi * f0 * t);
	w = b (get) * sin (k * 2 * pi * f0 * t);
	get = get + 1;
	reconstructed = reconstructed + v + w;
end

plot (t, reconstructed, 'g');







