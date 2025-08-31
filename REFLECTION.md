# Reflective Summary: Using Copilot in Full-Stack Development

## How Copilot Helped

Working with Copilot throughout this project made the development process smoother and more efficient. For example, Copilot quickly generated the boilerplate code I needed for CORS policies and API endpoints, which saved me a lot of setup time and let me focus on building features.

When I ran into issues, Copilot was there with helpful suggestions—like adding exception handling to catch errors and display them in the UI. This made debugging less stressful and helped me deliver a more robust application.

Structuring the JSON responses was also easier thanks to Copilot. It recommended using anonymous types and nesting objects for the Category field, which matched my front-end models perfectly and sped up integration.

On the performance side, Copilot suggested simple caching strategies for the back-end and pointed out where I could avoid redundant API calls on the front-end. These optimizations made the app feel faster and more responsive.

## Challenges and How Copilot Helped

One challenge I faced was making sure the front-end only fetched data once, to avoid unnecessary API calls. Copilot suggested using the `OnInitializedAsync` method in Blazor, which solved the problem neatly.

Another challenge was preventing repeated server-side computation. Copilot recommended using static caching for small datasets, which improved response times and reduced server load.

## What I Learned

Using Copilot taught me how valuable AI assistance can be in a full-stack project. It’s great for generating integration code, catching common mistakes, and speeding up prototyping. However, I also learned that it’s important to review Copilot’s suggestions, especially for more complex optimizations or architectural decisions.

Overall, Copilot made me more productive and confident in my code. It’s a powerful tool for both front-end and back-end development, and I look forward to using it in future projects.

---

**Project is now ready for deployment and peer review.**