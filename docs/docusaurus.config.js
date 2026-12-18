// @ts-check
// `@type` JSDoc annotations allow editor autocompletion and type checking
// (when paired with `@ts-check`).
// There are various equivalent ways to declare your Docusaurus config.
// See: https://docusaurus.io/docs/api/docusaurus-config

import {themes as prismThemes} from 'prism-react-renderer';

// This runs in Node.js - Don't use client-side code here (browser APIs, JSX...)

/** @type {import('@docusaurus/types').Config} */
const config = {
  title: 'Torinyan Public Tools',
  tagline: 'Docs for Public Tools by Torinyan',
  favicon: 'img/favicon.ico',

  // Future flags, see https://docusaurus.io/docs/api/docusaurus-config#future
  future: {
    v4: true, // Improve compatibility with the upcoming Docusaurus v4
  },

  // Set the production url of your site here
  url: 'https://tori-nyan.github.io',
  // Set the /<baseUrl>/ pathname under which your site is served
  // For GitHub pages deployment, it is often '/<projectName>/'
  baseUrl: '/Public-Tools/',

  // GitHub pages deployment config.
  // If you aren't using GitHub pages, you don't need these.
  organizationName: 'Tori-Nyan', // Usually your GitHub org/user name.
  projectName: 'Public-Tools', // Usually your repo name.

  onBrokenLinks: 'throw',

  // Even if you don't use internationalization, you can use this field to set
  // useful metadata like html lang. For example, if your site is Chinese, you
  // may want to replace "en" with "zh-Hans".
  i18n: {
    defaultLocale: 'en',
    locales: ['en'],
  },

  presets: [
    [
      'classic',
      /** @type {import('@docusaurus/preset-classic').Options} */
      ({
        docs: {
          routeBasePath: '/', // Serve the docs at the site's root
          sidebarPath: './sidebars.js',
        },
        blog: false, // disable the blog plugin
        theme: {
          customCss: './src/css/custom.css',
        },
      }),
    ],
  ],

  themeConfig:
    /** @type {import('@docusaurus/preset-classic').ThemeConfig} */
    ({
      image: 'img/social-card.png',
      colorMode: {
        respectPrefersColorScheme: true,
      },
      navbar: {
        title: 'Torinyan Public Tools',
        logo: {
          alt: 'Evil Saport Bot',
          src: 'img/avatar-icon-rounded.svg',
        },
        items: [
          {
            type: 'docSidebar',
            sidebarId: 'docsSidebar',
            label: 'Docs',
            position: 'left',
          },
          {
            to: '/tags',
            label: 'Tags',
            position: 'left',
          },
          {
            href: 'https://github.com/Tori-Nyan',
            label: 'GitHub',
            position: 'right',
          },
        ],
      },
      footer: {
        style: 'dark',
        links: [
          {
            title: 'Docs',
            items: [
              {
                label: 'Docs Home',
                to: '/intro',
              },
              {
                label: 'Tags',
                to: '/tags',
              },
            ],
          },
          {
            title: 'Store Pages',
            items: [
              {
                label: 'Booth',
                href: 'https://tori-nyan.booth.pm/',
              },
              {
                label: 'Jinxxy',
                href: 'https://jinxxy.com/Torinyan/products',
              },
              {
                label: 'Boosty',
                href: 'https://boosty.to/torinyan',
              },
              {
                label: 'Gumroad',
                href: 'https://torinyan.gumroad.com/',
              },
            ],
          },
          {
            title: 'More',
            items: [
              {
                label: 'VPM Repo',
                href: 'https://tori-nyan.github.io/VPMRepo/',
              },
              {
                label: 'GitHub',
                href: 'https://github.com/Tori-Nyan',
              },
            ],
          },
        ],
        copyright: `Copyright © ${new Date().getFullYear()} Torinyan. Built with Docusaurus.`,
      },
      prism: {
        theme: prismThemes.github,
        darkTheme: prismThemes.dracula,
      },
    }),
};

export default config;
