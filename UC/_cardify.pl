#!/usr/bin/perl
# One-off transform: wrap UC main content in .vp-card > .vp-card-header + .vp-card-body
# and rename .vp-edit-form-actions -> .vp-form-actions.
use strict;
use warnings;

my @files = glob("UC/*.ascx");
my ($done, @skipped) = (0);

for my $file (@files) {
    open my $in, '<', $file or die "open $file: $!";
    my @lines = <$in>;
    close $in;

    # global class rename (safe, same-line)
    for my $l (@lines) { $l =~ s/vp-edit-form-actions/vp-form-actions/g; }

    # locate first <h3 class="vp-page-title">
    my ($h3idx) = grep { $lines[$_] =~ /<h3 class="vp-page-title">/ } 0..$#lines;
    if (!defined $h3idx) { push @skipped, "$file (no title)"; }
    else {
        my $h3 = $lines[$h3idx];
        if ($h3 =~ /<h3 class="vp-page-title">(.*?)<\/h3>/) {
            my $title = $1;
            my ($ind) = $h3 =~ /^(\s*)/;
            $ind //= '        ';

            # is the h3 inside an <asp:Panel>? (last panel tag before h3 is an opener)
            my ($lastopen, $lastclose) = (-1, -1);
            for my $i (0 .. $h3idx) {
                $lastopen  = $i if $lines[$i] =~ /<asp:Panel\b/;
                $lastclose = $i if $lines[$i] =~ /<\/asp:Panel>/;
            }
            my $inpanel = $lastopen > $lastclose;

            my $closeidx;
            if ($inpanel) {
                for my $i ($h3idx + 1 .. $#lines) {
                    if ($lines[$i] =~ /<\/asp:Panel>/) { $closeidx = $i; last; }
                }
            } else {
                # prefer close before vp-spacer-38; else the </div> before final </div>
                my $sidx = -1;
                for my $i ($h3idx + 1 .. $#lines) {
                    if ($lines[$i] =~ /vp-spacer-38/) { $sidx = $i; last; }
                }
                if ($sidx >= 0) {
                    my $j = $sidx - 1;
                    $j-- while $j > $h3idx && $lines[$j] =~ /^\s*$/;
                    $closeidx = $j;
                } else {
                    # last pure </div> line = uc-wrap close; take the one before it
                    my @pure;
                    for my $i (0 .. $#lines) {
                        push @pure, $i if $lines[$i] =~ /^\s*<\/div>\s*$/;
                    }
                    $closeidx = $pure[-2] if @pure >= 2;
                }
            }

            if (defined $closeidx && $closeidx > $h3idx && $lines[$closeidx] =~ /<\/div>|<\/asp:Panel>/) {
                $lines[$h3idx] =
                    "$ind<div class=\"vp-card\">\n" .
                    "$ind    <div class=\"vp-card-header\"><h3 class=\"vp-card-title\">$title</h3></div>\n" .
                    "$ind    <div class=\"vp-card-body\">\n";
                splice(@lines, $closeidx, 0, "$ind    </div>\n", "$ind</div>\n");
                $done++;
            } else {
                push @skipped, "$file (no close point)";
            }
        } else {
            push @skipped, "$file (h3 parse)";
        }
    }

    open my $out, '>', $file or die "write $file: $!";
    print $out @lines;
    close $out;
}

print "transformed: $done\n";
print "skipped:\n  ", join("\n  ", @skipped), "\n" if @skipped;
