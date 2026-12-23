
% i am a comment
% me too

function [A] = F1 (b, c)

disp ('Entering F1');

Q = 'F1';

% [s, p] = F2 (7, 9);

% A = [s p]';

A = b * c;

disp ('Leaving F1');

% if b > 1,
	% if c > 3,
		% A = f3 (1);
		% disp ('1111')
	% else
		% A = f3 (10);
		% disp ('2222')
	% end
	
% else
	% if c > 5,
		% A = f3 (6);
		% disp ('3333')
	% else
		% A = f3 (60);
		% disp ('4444')
	% end
% end




% [pp, qq] = f2 (5, 6, 7);

% disp (sprintf ('print inside F1, A = %d', A));
