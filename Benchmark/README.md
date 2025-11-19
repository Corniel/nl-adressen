# Benchmarks

| Method                    | Mean     |
|-------------------------- |---------:|
| Reference                 | 20.14 ms |
| Reference_parallel        | 17.61 ms |
| With_ArrayPool            | 17.69 ms |
| With_ArrayPool_Trim_Start | 19.16 ms |
| Starts_with               | 21.10 ms |


| Method                    | Mean     |
|-------------------------- |---------:|
| Straat via postcode       | 130.0 us |
| Straat via postcode*      | 165.2 us |
* Zonder pre-filter op provincie ranges
