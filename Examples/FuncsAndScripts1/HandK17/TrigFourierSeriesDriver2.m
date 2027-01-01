
%
% TrigFourierSeriesDriver2 
%
%   - test driver for trigonometric Fourier series function
%   - pulse train
%

% https://www.dspguide.com/ch13/4.htm

%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%

% scenario parameters

T = 0.4; % time for 1 period
t0 = 0.0; % time of rising edge
tau = 0.022; % pulse width
N = 257;

% dependent parameters

t1 = t0 + tau; % time of falling edge
f0 = 1 / T;
t = linspace (0, T, N);
dt = t (2) - t (1);

%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%

% one period of pulse train
signal = zeros (1, N);

for n = 1:length (signal)
	tn = t (n);
	
	if tn >= t0 && tn <= t1,
		signal (n) = 1;
	end
end

%%%%%%%%%%%%%%%%%%%%%%%%%%%

figure (1) ; clf ; plot (t, signal, 'r') ; hold on

% K is the number of harmonics to calculate
% harmonics = [1 : K]

K = 8; 
[a0, a, b] = TrigFourierSeries (signal, t, K);
mags = sqrt (a.^2 + b.^2);
mags = [a0 mags];

freqs = (0 : K);
figure (2) ; clf ; hold on ; plot (freqs, mags); plot (freqs, mags, '*', 'Size', 0.1);







