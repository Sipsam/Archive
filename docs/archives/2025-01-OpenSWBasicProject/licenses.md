# 2025-01-OpenSWBasicProject third-party materials

## Project findings

The exported bill spreadsheet, finance data, classification outputs and training checkpoints have distinct provenance. Provider access and coverage of derived outputs remain unverified.

[License conditions and audit method](../../archive-licenses.md)

## Evidence coverage

49 distinct blobs across 1 distinct project trees. Each manifest or notice links to one occurrence of its exact bytes. Ref tips sharing a tree are grouped below.

## Preserved snapshots

- 7169b60aa85e458f95e9363457cc37f4fc817a25 - main (2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2), refs/heads/2025-01-OpenSWBasicProject/back (be98bbffe0cf64236948e916d252486835796bfe), refs/heads/2025-01-OpenSWBasicProject/front (be98bbffe0cf64236948e916d252486835796bfe)

## Dependency evidence

- [backend/requirements.txt](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/requirements.txt) - 02734362489978048724d7e22187207a47acb89a
- [frontend/package.json](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/frontend/package.json) - 0a673482fc633af4da237b819eb0d6cbb54e1745

## Declared and resolved packages

License values identify archive declarations or linked version-specific registry metadata. Version ranges identify requested versions. Package distribution notices, modification history and inclusion in shipped artifacts require independent verification.

No package coordinates were resolved from a supported manifest.

## Bundled assets and data

Counts refer to distinct objects grouped by filename extension. Authorship, commercial use and redistribution for individual objects remain unverified.

- Data - 1 objects - [backend/data/bills_with_sectors_cleaned.xlsx](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/data/bills_with_sectors_cleaned.xlsx)
- Fonts - 2 objects - [frontend/fonts/BMHANNA.woff](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/frontend/fonts/BMHANNA.woff)

## Existing license and notice evidence

No matching evidence identified in the enumerated paths.

## Rights and release limitations

Project authorship does not establish ownership of all included materials. Where evidence is missing, commercial use, modification, attribution and redistribution terms remain unverified.

## Source-level use

Static import evidence identifies components used by the source. Where a version is unavailable the upstream link identifies the provider only.

- django - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/admin.py) - [upstream](https://www.djangoproject.com/foundation/faq/#what-are-django-s-licensing-terms)
- numpy - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/management/commands/classify_sector.py) - [upstream](https://github.com/numpy/numpy)
- pandas - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/management/commands/classify_sector.py) - [upstream](https://pandas.pydata.org/about/citing.html)
- requests - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/management/commands/collect_sector.py) - [upstream](https://github.com/psf/requests)
- rest_framework - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/serializers.py) - [upstream](https://www.django-rest-framework.org/#license)
- sklearn - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/management/commands/classify_sector.py) - [upstream](https://github.com/scikit-learn/scikit-learn)
- torch - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/management/commands/classify_sector.py) - [upstream](https://github.com/pytorch/pytorch)
- transformers - [source file](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/api/management/commands/classify_sector.py) - [upstream](https://github.com/huggingface/transformers)

## Public release lookup

- [Original releases](https://github.com/Sipsam/2025-01-OpenSWBasicProject/releases) - Public metadata unavailable.
- Archive namespace: no matching public tag in the release listing.

## Additional build and environment records

- [backend/requirements.txt](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/backend/requirements.txt)

| Material | Version | Use | Recorded license | Official source |
| --- | --- | --- | --- | --- |
| Django | ==5.2.2 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/Django/5.2.2/json) |
| Jinja2 | ==3.1.6 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/Jinja2/3.1.6/json) |
| MarkupSafe | ==3.0.2 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/MarkupSafe/3.0.2/json) |
| PyYAML | ==6.0.2 | environment declaration; depth unresolved | MIT License | [source](https://pypi.org/pypi/PyYAML/6.0.2/json) |
| asgiref | ==3.8.1 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/asgiref/3.8.1/json) |
| certifi | ==2025.4.26 | environment declaration; depth unresolved | Mozilla Public License 2.0 (MPL 2.0) | [source](https://pypi.org/pypi/certifi/2025.4.26/json) |
| charset-normalizer | ==3.4.2 | environment declaration; depth unresolved | MIT License | [source](https://pypi.org/pypi/charset-normalizer/3.4.2/json) |
| colorama | ==0.4.6 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/colorama/0.4.6/json) |
| filelock | ==3.18.0 | environment declaration; depth unresolved | Unlicense | [source](https://pypi.org/pypi/filelock/3.18.0/json) |
| fsspec | ==2025.5.1 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/fsspec/2025.5.1/json) |
| idna | ==3.10 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/idna/3.10/json) |
| mpmath | ==1.3.0 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/mpmath/1.3.0/json) |
| networkx | ==3.5 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/networkx/3.5/json) |
| numpy | ==2.3.0 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/numpy/2.3.0/json) |
| packaging | ==25.0 | environment declaration; depth unresolved | Apache Software License | [source](https://pypi.org/pypi/packaging/25.0/json) |
| pandas | ==2.3.0 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/pandas/2.3.0/json) |
| python-dateutil | ==2.9.0.post0 | environment declaration; depth unresolved | Apache Software License | [source](https://pypi.org/pypi/python-dateutil/2.9.0.post0/json) |
| pytz | ==2025.2 | environment declaration; depth unresolved | MIT License | [source](https://pypi.org/pypi/pytz/2025.2/json) |
| regex | ==2024.11.6 | environment declaration; depth unresolved | Apache Software License | [source](https://pypi.org/pypi/regex/2024.11.6/json) |
| requests | ==2.32.3 | environment declaration; depth unresolved | Apache Software License | [source](https://pypi.org/pypi/requests/2.32.3/json) |
| safetensors | ==0.5.3 | environment declaration; depth unresolved | Apache Software License | [source](https://pypi.org/pypi/safetensors/0.5.3/json) |
| setuptools | ==80.9.0 | environment declaration; depth unresolved | MIT | [source](https://pypi.org/pypi/setuptools/80.9.0/json) |
| six | ==1.17.0 | environment declaration; depth unresolved | MIT License | [source](https://pypi.org/pypi/six/1.17.0/json) |
| sqlparse | ==0.5.3 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/sqlparse/0.5.3/json) |
| sympy | ==1.14.0 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/sympy/1.14.0/json) |
| torch | ==2.7.1 | environment declaration; depth unresolved | BSD License | [source](https://pypi.org/pypi/torch/2.7.1/json) |
| tqdm | ==4.67.1 | environment declaration; depth unresolved | MIT License | [source](https://pypi.org/pypi/tqdm/4.67.1/json) |
| typing_extensions | ==4.14.0 | environment declaration; depth unresolved | PSF-2.0 | [source](https://pypi.org/pypi/typing_extensions/4.14.0/json) |
| tzdata | ==2025.2 | environment declaration; depth unresolved | Apache Software License | [source](https://pypi.org/pypi/tzdata/2025.2/json) |
| urllib3 | ==2.4.0 | environment declaration; depth unresolved | MIT | [source](https://pypi.org/pypi/urllib3/2.4.0/json) |
| whitenoise | ==6.9.0 | environment declaration; depth unresolved | MIT License | [source](https://pypi.org/pypi/whitenoise/6.9.0/json) |

## External asset and service references

A reference identifies a provider in the cited source or document. Access terms, response data and the license of an individual CDN-hosted asset require separate evidence.

- Font Awesome - [archive evidence](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/frontend/index.html) - [provider](https://fontawesome.com/license)
- Google Fonts - [archive evidence](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/frontend/index.html) - [provider](https://developers.google.com/fonts/faq)
- cdnjs CDN - [archive evidence](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/frontend/index.html) - [provider](https://cdnjs.com/)
- jsDelivr CDN - [archive evidence](https://github.com/Sipsam/Archive/blob/2468cb42bb92ddf2687e7b4d6c109b1cbf2e44b2/2025-01-OpenSWBasicProject/frontend/index.html) - [provider](https://www.jsdelivr.com/terms)
