export default function ClickModelCard({ parameters }) {
  return <section className="panel">
    <h2>Tıklama modeli varsayımları</h2>
    {!parameters ? <p>Henüz deney çalıştırılmadı</p> : <>
      <dl className="precision-meta">
        <div><dt>α alakalı</dt><dd>{parameters.relevantAttractiveness}</dd></div>
        <div><dt>α alakasız</dt><dd>{parameters.nonRelevantAttractiveness}</dd></div>
        <div><dt>Derinlik</dt><dd>{parameters.depth}</dd></div>
      </dl>
      <p>P(tık, r) = θ(r) × α · θ(r) = 1/log2(r+1)</p>
      <p className="precision-note">Tahmini olasılıklar; α değerleri gerçek tıklamalardan öğrenilmemiştir.</p>
      <div className="ranking-table-scroll" role="region" aria-label="Pozisyon olasılıkları" tabIndex={0}>
        <table className="zone-table">
          <thead><tr>{['r', 'Bakma', 'Tık | alakalı', 'Tık | alakasız'].map(label => <th key={label} scope="col">{label}</th>)}</tr></thead>
          <tbody>{parameters.positions.map(p => <tr key={p.rank}>
            <th scope="row">{p.rank}</th>
            {[p.examination, p.clickIfRelevant, p.clickIfNotRelevant].map((value, i) => <td key={i} className="ranking-number">{value.toFixed(4)}</td>)}
          </tr>)}</tbody>
        </table>
      </div>
    </>}
  </section>
}
