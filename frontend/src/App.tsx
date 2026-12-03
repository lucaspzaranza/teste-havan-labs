import { useState, type FormEvent, type KeyboardEvent } from 'react'
import { createCustomer, getCustomers, type Customer } from './services/customerService'
import './App.css'

type Address = {
  street?: string
  logradouro?: string
  neighborhood?: string
  bairro?: string
  city?: string
  localidade?: string
  state?: string
  uf?: string
}

type Feedback = {
  message: string
  kind: 'error' | 'success'
}

function App() {
  const [activePage, setActivePage] = useState<'new' | 'customers'>('new')
  const [customers, setCustomers] = useState<Customer[]>([])
  const [customersLoading, setCustomersLoading] = useState(false)
  const [customersError, setCustomersError] = useState('')
  const [zipCode, setZipCode] = useState('')
  const [address, setAddress] = useState({
    street: '',
    neighborhood: '',
    city: '',
    state: '',
  })
  const [number, setNumber] = useState('')
  const [complement, setComplement] = useState('')
  const [loading, setLoading] = useState(false)
  const [submitting, setSubmitting] = useState(false)
  const [feedback, setFeedback] = useState<Feedback | null>(null)

  async function showCustomers() {
    setActivePage('customers')
    setCustomersLoading(true)
    setCustomersError('')

    try {
      setCustomers(await getCustomers())
    } catch (error) {
      setCustomersError(error instanceof Error
        ? error.message
        : 'Erro ao carregar os clientes.')
    } finally {
      setCustomersLoading(false)
    }
  }

  function showNewCustomer() {
    setActivePage('new')
  }

  async function searchZipCode() {
    const digits = zipCode.replace(/\D/g, '')

    if (digits.length !== 8) {
      setFeedback({
        message: 'Informe um CEP válido com 8 dígitos.',
        kind: 'error',
      })
      return
    }

    setLoading(true)
    setFeedback(null)

    try {
      const response = await fetch(`/api/zipcodes/${digits}`)

      if (!response.ok) {
        const message = response.status === 404
          ? 'CEP não encontrado.'
          : 'Não foi possível consultar o CEP agora.'

        throw new Error(message)
      }

      const result = await response.json() as Address & {
        erro?: boolean
        message?: string
      }

      if (result.erro) {
        throw new Error(result.message || 'CEP não encontrado.')
      }

      const nextAddress = {
        street: result.logradouro ?? result.street ?? '',
        neighborhood: result.bairro ?? result.neighborhood ?? '',
        city: result.localidade ?? result.city ?? '',
        state: result.uf ?? result.state ?? '',
      }

      if (!Object.values(nextAddress).some(Boolean)) {
        throw new Error(
          'A resposta da consulta não trouxe os dados do endereço.',
        )
      }

      setAddress(nextAddress)
      setFeedback({
        message: 'Endereço preenchido com sucesso.',
        kind: 'success',
      })
    } catch (error) {
      const message = error instanceof Error
        ? error.message
        : 'Erro ao consultar o CEP.'

      setFeedback({ message, kind: 'error' })
    } finally {
      setLoading(false)
    }
  }

  function handleZipCodeKeyDown(event: KeyboardEvent<HTMLInputElement>) {
    if (event.key === 'Enter') {
      event.preventDefault()
      void searchZipCode()
    }
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    const formData = new FormData(event.currentTarget)
    const value = (fieldName: string) => String(formData.get(fieldName) ?? '').trim()

    setSubmitting(true)
    setFeedback(null)

    try {
      await createCustomer({
        name: value('name'),
        phone: value('phone'),
        zipCode: value('zipcode'),
        street: value('street'),
        neighborhood: value('neighborhood'),
        city: value('city'),
        state: value('state'),
        number: value('number'),
        complement: value('complement') || null,
      })

      setFeedback({
        message: 'Cliente cadastrado com sucesso.',
        kind: 'success',
      })
    } catch (error) {
      const message = error instanceof Error
        ? error.message
        : 'Erro ao cadastrar o cliente.'

      setFeedback({ message, kind: 'error' })
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <main className="page-shell">
      <header className="topbar">
        <a className="brand" href="#inicio" aria-label="Havan - início">
          <img src="/logo.png" alt="Havan" />
        </a>
        <nav className="main-nav" aria-label="Navegação principal">
          <button
            className={`nav-link ${activePage === 'new' ? 'active' : ''}`}
            type="button"
            onClick={showNewCustomer}
            aria-current={activePage === 'new' ? 'page' : undefined}
          >
            Novo cadastro
          </button>
          <button
            className={`nav-link ${activePage === 'customers' ? 'active' : ''}`}
            type="button"
            onClick={() => void showCustomers()}
            aria-current={activePage === 'customers' ? 'page' : undefined}
          >
            Clientes
          </button>
        </nav>
        <span className="topbar-label">ÁREA DE CLIENTES</span>
      </header>

      <section className="content" id="inicio">
        {activePage === 'new' ? <>
        <div className="intro">
          <div className="eyebrow">
            <span className="eyebrow-mark" />
            NOVO CADASTRO
          </div>
          <h1>
            Vamos começar
            <br />
            pelo <span>seu cliente.</span>
          </h1>
          <p>Preencha os dados abaixo para criar um novo cadastro.</p>
        </div>

        <form className="form-card" onSubmit={handleSubmit}>
          <div className="section-heading">
            <span className="section-number">01</span>
            <div>
              <h2>Dados pessoais</h2>
              <p>Informações de contato do cliente</p>
            </div>
          </div>

          <div className="field-grid personal-grid">
            <label className="field field-full">
              <span>Nome completo</span>
              <input
                name="name"
                autoComplete="name"
                placeholder="Ex.: Maria da Silva"
                required
              />
            </label>

            <label className="field">
              <span>Telefone</span>
              <input
                name="phone"
                type="tel"
                autoComplete="tel"
                placeholder="(00) 00000-0000"
                required
              />
            </label>
          </div>

          <div className="section-heading address-heading">
            <span className="section-number">02</span>
            <div>
              <h2>Endereço</h2>
              <p>Busque pelo CEP para preencher automaticamente</p>
            </div>
          </div>

          <div className="field-grid">
            <div className="field field-full">
              <label htmlFor="zipcode">CEP</label>
              <div className="zip-row">
                <input
                  id="zipcode"
                  name="zipcode"
                  inputMode="numeric"
                  autoComplete="postal-code"
                  placeholder="00000-000"
                  maxLength={9}
                  value={zipCode}
                  onChange={(event) => {
                    const value = event.target.value
                      .replace(/[^\d-]/g, '')
                      .slice(0, 9)

                    setZipCode(value)
                  }}
                  onKeyDown={handleZipCodeKeyDown}
                  required
                />
                <button
                  className="search-button"
                  type="button"
                  onClick={() => void searchZipCode()}
                  disabled={loading}
                >
                  {loading ? (
                    <>
                      <span className="spinner" />
                      Buscando
                    </>
                  ) : (
                    <>
                      Buscar <span aria-hidden="true">↗</span>
                    </>
                  )}
                </button>
              </div>
            </div>

            <label className="field field-full">
              <span>Logradouro</span>
              <input
                name="street"
                autoComplete="address-line1"
                placeholder="Rua, avenida, travessa..."
                value={address.street}
                onChange={(event) => {
                  setAddress({ ...address, street: event.target.value })
                }}
                required
              />
            </label>

            <label className="field">
              <span>Número</span>
              <input
                name="number"
                placeholder="Nº"
                value={number}
                onChange={(event) => setNumber(event.target.value)}
                required
              />
            </label>

            <label className="field">
              <span>
                Complemento <em>OPCIONAL</em>
              </span>
              <input
                name="complement"
                autoComplete="address-line2"
                placeholder="Apto, bloco, sala..."
                value={complement}
                onChange={(event) => setComplement(event.target.value)}
              />
            </label>

            <label className="field">
              <span>Bairro</span>
              <input
                name="neighborhood"
                autoComplete="address-level3"
                placeholder="Bairro"
                value={address.neighborhood}
                onChange={(event) => {
                  setAddress({ ...address, neighborhood: event.target.value })
                }}
                required
              />
            </label>

            <label className="field">
              <span>Cidade</span>
              <input
                name="city"
                autoComplete="address-level2"
                placeholder="Cidade"
                value={address.city}
                onChange={(event) => {
                  setAddress({ ...address, city: event.target.value })
                }}
                required
              />
            </label>

            <label className="field field-full">
              <span>UF</span>
              <input
                className="state-input"
                name="state"
                autoComplete="address-level1"
                placeholder="UF"
                maxLength={2}
                value={address.state}
                onChange={(event) => {
                  setAddress({
                    ...address,
                    state: event.target.value.toUpperCase(),
                  })
                }}
                required
              />
            </label>
          </div>

          {feedback && (
            <p className={`feedback ${feedback.kind}`} role="status">
              {feedback.kind === 'success' ? '✓' : '!'} {feedback.message}
            </p>
          )}

          <div className="form-footer">
            <span>
              <span className="required-mark">*</span> Campos obrigatórios
            </span>
            <button
              className="submit-button"
              type="submit"
              disabled={submitting}
            >
              {submitting ? 'Cadastrando...' : 'Cadastrar cliente'}
              {!submitting && <span aria-hidden="true">→</span>}
            </button>
          </div>
        </form>
        </> : <>
          <div className="intro">
            <div className="eyebrow">
              <span className="eyebrow-mark" />
              CLIENTES CADASTRADOS
            </div>
            <h1>Lista de <span>clientes.</span></h1>
            <p>Confira os dados dos clientes cadastrados.</p>
          </div>

          <section className="customers-card" aria-live="polite" aria-busy={customersLoading}>
            <div className="customers-heading">
              <div>
                <h2>Todos os clientes</h2>
                {!customersLoading && !customersError && (
                  <p>{customers.length} {customers.length === 1 ? 'cliente' : 'clientes'}</p>
                )}
              </div>
              <button className="refresh-button" type="button" onClick={() => void showCustomers()} disabled={customersLoading}>
                {customersLoading ? 'Carregando...' : 'Atualizar'}
              </button>
            </div>

            {customersLoading ? (
              <p className="list-message">Carregando clientes...</p>
            ) : customersError ? (
              <p className="list-message error" role="alert">{customersError}</p>
            ) : customers.length === 0 ? (
              <p className="list-message">Ainda não há clientes cadastrados.</p>
            ) : (
              <div className="customer-list">
                {customers.map((customer) => (
                  <article className="customer-item" key={customer.id}>
                    <div className="customer-item-heading">
                      <h3>{customer.name}</h3>
                      <span>#{customer.id}</span>
                    </div>
                    <dl className="customer-details">
                      <div><dt>Telefone</dt><dd>{customer.phone}</dd></div>
                      <div><dt>CEP</dt><dd>{customer.zipCode}</dd></div>
                      <div><dt>Cadastro</dt><dd>{new Intl.DateTimeFormat('pt-BR').format(new Date(customer.createdAt))}</dd></div>
                      <div className="address-detail"><dt>Endereço</dt><dd>{customer.street}, {customer.number}{customer.complement ? ` · ${customer.complement}` : ''} — {customer.neighborhood}, {customer.city}/{customer.state}</dd></div>
                    </dl>
                  </article>
                ))}
              </div>
            )}
          </section>
        </>}

        <footer className="page-footer">
          <span>HAVAN LABS</span>
          <span>
            CADASTRO DE CLIENTES <i>·</i> 2026
          </span>
        </footer>
      </section>
    </main>
  )
}

export default App
