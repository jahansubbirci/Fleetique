return (function () {
    const keys = Object.keys(localStorage);

    const idTokenKey = keys.find(k => k.includes('[iam]id_token'));
    const customerKey = keys.find(k => k.includes('[MAEU]selectedCustomerCode'));

    return {
        idToken: idTokenKey ? localStorage.getItem(idTokenKey) : null,
        selectedCustomerCode: customerKey ? localStorage.getItem(customerKey) : null
    };
})();

