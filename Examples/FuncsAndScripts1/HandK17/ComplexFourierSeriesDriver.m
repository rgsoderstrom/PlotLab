
% ComplexFourierSeriesDriver

%  test complex form of Fourier series
%  - H&K section 17.5 equation 25

% pulse train of fig. 17-8

T = 0.5; % time for 1 period
f0 = 1 / T;

% N is number of time domain points
N = 257;         
t = linspace (0, T, N);
dt = t (2) - t (1);

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% generate time signals

if true, % pulse train
	rising = 80; % index of rising edge
	Widths = [40 35 30 25]; % in samples

	timeDomain = zeros (N, length (Widths));

	for n = 1:length (Widths),
		width = Widths (n);
		falling = rising + width; % index of falling edge 

		timeDomain (rising:falling, n) = ones (width, 1);
	end

else % sinusoids
	freqs = [1 2   3] * f0;
	ampls = [1 0.5 0.25];

	timeDomain = zeros (N, length (freqs));

	for n = 1:length (freqs),
		freq = freqs (n);
		ampl = ampls (n);

		timeDomain (:, n) = ampl * sin (2 * pi * freq * t');
	end
end


%%%%%%%%%%%%%%%%%%%%%%%%%%%

% calculate Fourier series

K = 15; % number of coefficients to calculate

freqDomain = zeros (K + 1, cols (timeDomain));

for n = 1:cols (timeDomain),
	signal = timeDomain (:, n);
	signal2 = signal';
	coefs = ComplexFourierSeries (signal2, t, K);
	freqDomain (:, n) = coefs';
end

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% plot time series

colors = ['r', 'g', 'b', 'k'];
colorIndex = 1;

figure (1) ; clf ; hold on ; title ('time series');

for n = 1:cols (timeDomain),
	plot (t, timeDomain (:, n), colors (colorIndex));
	
	colorIndex = colorIndex + 1;
	
	if colorIndex > length (colors),
		colorIndex = 1;
	end
end

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% plot frequency domain

figure (2) ; clf ; hold on

colorIndex = 1;

mags = mag (freqDomain);
freqScale = f0 * (0:K);

for m = 1:cols (mags),
	color = colors (colorIndex);

	colorIndex = colorIndex + 1;
	
	if colorIndex > length (colors),
		colorIndex = 1;
	end
	
	plot (freqScale, mags (:, m), color);
	plot (freqScale, mags (:, m), '*', 'Size', 0.1, color);
end
