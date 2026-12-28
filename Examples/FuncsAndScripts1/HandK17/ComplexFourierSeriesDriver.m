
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

rising = 80; % index of rising edge
Widths = [40 35 30 25]; % in samples

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% generate time signals

timeDomain = zeros (N, length (Widths));

for n = 1:length (Widths),
	width = Widths (n);
	falling = rising + width; % index of falling edge 

	timeDomain (rising:falling, n) = ones (width, 1);
end

% return

%%%%%%%%%%%%%%%%%%%%%%%%%%%

% calculate Fourier series

K = 10; % number of coefficients to calculate

freqDomain = zeros (K + 1, length (Widths));

for n = 1:length (Widths),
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

for n = 1:length (Widths),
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
plot (mags (:,1))
plot (mags (:,2))
plot (mags (:,3))
plot (mags (:,4))

% for width = Widths,
	% falling = rising + width; % index of falling edge 

	% signal = zeros (1, N);
	% signal (rising:falling) = ones (1, width);

	% figure (1) ; 
	% plot (t, signal); 

	% K = 7;

	% coefs = ComplexFourierSeries (signal, t, K);
	% freqs = f0 * (0 : 1 : length (coefs) - 1);
	% figure (2) ; 

	% % disp (color)
	% % disp (colorIndex)
	
	% switch colorIndex
		% case 1
			% % color = 'r';
			% colorIndex = colorIndex + 1;
		% case 2
			% % color = 'g';
			% colorIndex = colorIndex + 1;
		% case 3
			% % color = 'b';
			% colorIndex = colorIndex + 1;
		% case 4
			% % color = 'k';
			% colorIndex = 1;
	% end

	% tau = (width/(N-1)) * T;
	% f1 = 1 / tau;
	% % 

	% color = colors (colorIndex);
	
	% % plot (f1, 0, '*', 'Size', 0.2) ; 
	% plot (freqs, mag (coefs), color); % , '*', 'Size', 0.2) ; 
	% % hold on
% end

%%%%%%%%%%%%%%%%%%%%%%%%%%%


