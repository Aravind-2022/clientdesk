INSERT INTO clients (id, name) VALUES
  (gen_random_uuid(), 'Acme Corp'), (gen_random_uuid(), 'Globex'), (gen_random_uuid(), 'Initech'),
  (gen_random_uuid(), 'Umbrella'), (gen_random_uuid(), 'Stark Labs'), (gen_random_uuid(), 'Wayne Tech')
ON CONFLICT (name) DO NOTHING;

INSERT INTO projects (id, name, client_id, status, budget, due_date, created_at_utc)
SELECT gen_random_uuid(),
       (ARRAY['Website redesign','Mobile app','CRM integration','Data migration',
              'Analytics dashboard','Security audit','API gateway','Billing portal'])[(i % 8) + 1]
         || ' v' || ((i / 8) + 1)::text,
       c.id,
       (ARRAY['Planning','Active','OnHold','Completed'])[((i * 3) % 4) + 1],
       50000 + ((i * 7) % 20) * 15000,
       make_date(2027, 1 + (i % 12), 5 + ((i * 3) % 20)),
       now()
FROM generate_series(0, 25) AS i
JOIN (SELECT id, row_number() OVER (ORDER BY name) - 1 AS rn FROM clients) c ON c.rn = i % 6
WHERE NOT EXISTS (SELECT 1 FROM projects);