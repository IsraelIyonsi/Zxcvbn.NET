// Generates, from the pinned upstream zxcvbn-ts language packs (see package.json):
//   1. the embedded localized dictionaries  -> src/Zxcvbn/Resources/dict.<name>-<lang>.txt.gz
//   2. the parity oracle fixtures           -> tests/Zxcvbn.Tests/TestData/oracle_<lang>.json
//
// The .gz word lists are the raw pack arrays joined by "\n" with no trailing newline (exactly
// what zxcvbn-ts itself consumes), gzipped deterministically (Node sets MTIME=0). The oracle is
// produced by running @zxcvbn-ts/core configured with {common + that language} over a curated
// corpus, so the C# port can be asserted byte-for-byte against the reference implementation.
//
// Run:  npm install && npm run generate
import { gzipSync } from 'node:zlib'
import { writeFileSync, mkdirSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { dirname, join } from 'node:path'
import { zxcvbn, zxcvbnOptions } from '@zxcvbn-ts/core'
import * as common from '@zxcvbn-ts/language-common'
import * as ptbr from '@zxcvbn-ts/language-pt-br'
import * as eses from '@zxcvbn-ts/language-es-es'

const here = dirname(fileURLToPath(import.meta.url))
const repoRoot = join(here, '..', '..')
const resourcesDir = join(repoRoot, 'src', 'Zxcvbn', 'Resources')
const testDataDir = join(repoRoot, 'tests', 'Zxcvbn.Tests', 'TestData')

const LANGUAGES = [
  { key: 'pt-br', pack: ptbr, oracle: 'oracle_pt_br.json' },
  { key: 'es-es', pack: eses, oracle: 'oracle_es.json' },
]

// ---- 1. Embedded dictionaries ------------------------------------------------
function writeDictionaries() {
  let files = 0
  let bytes = 0
  for (const { key, pack } of LANGUAGES) {
    for (const [name, words] of Object.entries(pack.dictionary)) {
      const text = words.join('\n') // raw, verbatim; no trailing newline
      const gz = gzipSync(Buffer.from(text, 'utf8'), { level: 9 })
      const out = join(resourcesDir, `dict.${name}.txt.gz`)
      writeFileSync(out, gz)
      files += 1
      bytes += gz.length
      console.log(`  dict.${name}.txt.gz  (${words.length} words, ${gz.length} B)`)
    }
  }
  console.log(`Wrote ${files} dictionary resources, ${(bytes / 1024).toFixed(1)} KiB gzipped total.`)
}

// ---- 2. Parity oracle --------------------------------------------------------
// Language-neutral cases (repeats, spatial, sequences, common/leaked passwords, l33t, numbers).
const SHARED = [
  'aaa', 'aaaaaaa', 'abcabcabc', 'abcdef', '123456', '1234567890', 'qwerty', 'asdfghjkl',
  'zxcvbn', 'password', 'p@ssw0rd', 'Tr0ub4dour', 'letmein', 'monkey', '11111111',
  'qazwsxedc', 'adgjmptw', '112233', 'passw0rd', 'baseball',
  // a spatial walk and a date, so the localized spatial (keyPattern) and date warnings are
  // exercised by the parity oracle, not just the English one.
  'tgbhnmju', '13-12-1990',
]
const PT_BR = [
  'senha', 'senha123', 'gabriel', 'Gabriel', 'joao', 'silva', 'souza', 'futebol', 'brasil',
  'saopaulo', 'amor', 'obrigado', 'cachorro', 'teclado', 'janeiro', 'março', 'segunda',
  'vermelho', 'verao', 'primavera', 'mercurio', 'aries', 'coelho', 'flamengo', 'saudade',
  'Gabriel2020', 'amoramor', 'senhasenha',
]
const ES = [
  'contraseña', 'antonio', 'manuel', 'garcia', 'rodriguez', 'futbol', 'madrid', 'barcelona',
  'hola', 'gracias', 'perro', 'teclado', 'enero', 'lunes', 'rojo', 'verano', 'primavera',
  'mercurio', 'aries', 'conejo', 'realmadrid', 'amor', 'antonio123', 'holahola', 'manuelmanuel',
]
const CORPUS = {
  'pt-br': [...SHARED, ...PT_BR],
  'es-es': [...SHARED, ...ES],
}

function oracleCase(password) {
  const r = zxcvbn(password)
  return {
    password,
    score: r.score,
    guesses: r.guesses,
    guessesLog10: r.guessesLog10,
    sequence: r.sequence.map((s) => ({ pattern: s.pattern, i: s.i, j: s.j, token: s.token })),
    feedback: { warning: r.feedback.warning ?? null, suggestions: r.feedback.suggestions ?? [] },
  }
}

function writeOracles() {
  for (const { key, pack, oracle } of LANGUAGES) {
    zxcvbnOptions.setOptions({
      dictionary: { ...common.dictionary, ...pack.dictionary },
      graphs: common.adjacencyGraphs,
      translations: pack.translations,
      useLevenshteinDistance: false,
    })
    const main = CORPUS[key].map(oracleCase)
    const data = { main, userInputs: [] }
    writeFileSync(join(testDataDir, oracle), `${JSON.stringify(data, null, 2)}\n`, 'utf8')
    console.log(`Wrote ${oracle}: ${main.length} cases.`)
  }
}

mkdirSync(resourcesDir, { recursive: true })
mkdirSync(testDataDir, { recursive: true })
console.log('Generating embedded dictionaries...')
writeDictionaries()
console.log('Generating parity oracles...')
writeOracles()
console.log('Done.')
