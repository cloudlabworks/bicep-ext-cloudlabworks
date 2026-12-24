targetScope = 'local'
extension cloudlabworks

param cloud string
param role string

resource lookup 'NC2Permissions' = {
  name: 'permissions-lookup'
  cloud: cloud
  role: role
}
output response object = json(lookup.responseJson!)
