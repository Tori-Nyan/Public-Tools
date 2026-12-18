import clsx from 'clsx';
import Link from '@docusaurus/Link';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
//import HomepageFeatures from '@site/src/components/HomepageFeatures';

import Heading from '@theme/Heading';
import styles from './index.module.css';

function HomepageHeader() {
  const {siteConfig} = useDocusaurusContext();
  return (
    <header className={clsx('hero hero--primary', styles.heroBanner)}>
      <div className="container">
        <Heading as="h1" className="hero__title">
          {siteConfig.title}
        </Heading>
        <p className="hero__subtitle">{siteConfig.tagline}</p>
        <div className={styles.buttons}>
          <Link className="button button--secondary button--lg" to="/intro">
            Go to Documentation
          </Link>
        </div>
      </div>
    </header>
  );
}

export default function Home() {
  //const {siteConfig} = useDocusaurusContext();
  return (
    <Layout title={`Hello from Torinyan`} description="Torinyan Public Toold documentation pages">
      <HomepageHeader />
      <main>
        <section>
          <div className="container">
            <p className={styles.homeParagraph}>
              These are the documentation pages for Torinyan Public Tools.<br /><br />
              All our publicly available features will be documented here.<br />
              If you're missing any features, or there are any mistakes in the docs, please do let us know.
            </p>
          </div>
        </section>
      </main>
    </Layout>
  );
  // <HomepageFeatures />
}
