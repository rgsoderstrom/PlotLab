
% i am a comment
% me too

function [z] = F3 (b)

disp ('Entering F3');

Q = 'F3';

if (b < 5)
	z = b * 10;
else
	z = b * 100;
end

% disp ('F3 error');
% z = p ^ 3;

disp ('leaving F3');
