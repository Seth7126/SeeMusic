using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000C00 RID: 3072
	public sealed class ShaderVariantCollection : Object
	{
		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06003B1E RID: 15134 RVA: 0x000B41B7 File Offset: 0x000B23B7
		public int shaderCount
		{
			get
			{
				return ShaderVariantCollection.get_shaderCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06003B20 RID: 15136 RVA: 0x000B4260 File Offset: 0x000B2460
		public int variantCount
		{
			get
			{
				return ShaderVariantCollection.get_variantCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06003B21 RID: 15137 RVA: 0x000B4272 File Offset: 0x000B2472
		public bool isWarmedUp
		{
			get
			{
				return ShaderVariantCollection.get_isWarmedUpDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x000B4284 File Offset: 0x000B2484
		public bool AddVariant(Shader shader, UnityEngine.Rendering.PassType passType, Il2CppStringArray keywords)
		{
			return ShaderVariantCollection.AddVariantDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(shader), passType, IL2CPP.Il2CppObjectBaseToPtr(keywords));
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x000B42AC File Offset: 0x000B24AC
		public bool RemoveVariant(Shader shader, UnityEngine.Rendering.PassType passType, Il2CppStringArray keywords)
		{
			return ShaderVariantCollection.RemoveVariantDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(shader), passType, IL2CPP.Il2CppObjectBaseToPtr(keywords));
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x000B42D4 File Offset: 0x000B24D4
		public bool ContainsVariant(Shader shader, UnityEngine.Rendering.PassType passType, Il2CppStringArray keywords)
		{
			return ShaderVariantCollection.ContainsVariantDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(shader), passType, IL2CPP.Il2CppObjectBaseToPtr(keywords));
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x000B42FC File Offset: 0x000B24FC
		public void Clear()
		{
			ShaderVariantCollection.ClearDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x000B430E File Offset: 0x000B250E
		public void WarmUp()
		{
			ShaderVariantCollection.WarmUpDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x000B4320 File Offset: 0x000B2520
		public static void Internal_Create(ShaderVariantCollection svc)
		{
			ShaderVariantCollection.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(svc));
		}

		// Token: 0x0400261F RID: 9759
		private static readonly ShaderVariantCollection.get_shaderCountDelegate get_shaderCountDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.get_shaderCountDelegate>("UnityEngine.ShaderVariantCollection::get_shaderCount");

		// Token: 0x04002620 RID: 9760
		private static readonly ShaderVariantCollection.get_variantCountDelegate get_variantCountDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.get_variantCountDelegate>("UnityEngine.ShaderVariantCollection::get_variantCount");

		// Token: 0x04002621 RID: 9761
		private static readonly ShaderVariantCollection.get_isWarmedUpDelegate get_isWarmedUpDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.get_isWarmedUpDelegate>("UnityEngine.ShaderVariantCollection::get_isWarmedUp");

		// Token: 0x04002622 RID: 9762
		private static readonly ShaderVariantCollection.AddVariantDelegate AddVariantDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.AddVariantDelegate>("UnityEngine.ShaderVariantCollection::AddVariant");

		// Token: 0x04002623 RID: 9763
		private static readonly ShaderVariantCollection.RemoveVariantDelegate RemoveVariantDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.RemoveVariantDelegate>("UnityEngine.ShaderVariantCollection::RemoveVariant");

		// Token: 0x04002624 RID: 9764
		private static readonly ShaderVariantCollection.ContainsVariantDelegate ContainsVariantDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.ContainsVariantDelegate>("UnityEngine.ShaderVariantCollection::ContainsVariant");

		// Token: 0x04002625 RID: 9765
		private static readonly ShaderVariantCollection.ClearDelegate ClearDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.ClearDelegate>("UnityEngine.ShaderVariantCollection::Clear");

		// Token: 0x04002626 RID: 9766
		private static readonly ShaderVariantCollection.WarmUpDelegate WarmUpDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.WarmUpDelegate>("UnityEngine.ShaderVariantCollection::WarmUp");

		// Token: 0x04002627 RID: 9767
		private static readonly ShaderVariantCollection.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<ShaderVariantCollection.Internal_CreateDelegate>("UnityEngine.ShaderVariantCollection::Internal_Create");

		// Token: 0x02000C01 RID: 3073
		// (Invoke) Token: 0x06003B29 RID: 15145
		private delegate int get_shaderCountDelegate(IntPtr @this);

		// Token: 0x02000C02 RID: 3074
		// (Invoke) Token: 0x06003B2B RID: 15147
		private delegate int get_variantCountDelegate(IntPtr @this);

		// Token: 0x02000C03 RID: 3075
		// (Invoke) Token: 0x06003B2D RID: 15149
		private delegate bool get_isWarmedUpDelegate(IntPtr @this);

		// Token: 0x02000C04 RID: 3076
		// (Invoke) Token: 0x06003B2F RID: 15151
		private delegate bool AddVariantDelegate(IntPtr @this, IntPtr shader, UnityEngine.Rendering.PassType passType, IntPtr keywords);

		// Token: 0x02000C05 RID: 3077
		// (Invoke) Token: 0x06003B31 RID: 15153
		private delegate bool RemoveVariantDelegate(IntPtr @this, IntPtr shader, UnityEngine.Rendering.PassType passType, IntPtr keywords);

		// Token: 0x02000C06 RID: 3078
		// (Invoke) Token: 0x06003B33 RID: 15155
		private delegate bool ContainsVariantDelegate(IntPtr @this, IntPtr shader, UnityEngine.Rendering.PassType passType, IntPtr keywords);

		// Token: 0x02000C07 RID: 3079
		// (Invoke) Token: 0x06003B35 RID: 15157
		private delegate void ClearDelegate(IntPtr @this);

		// Token: 0x02000C08 RID: 3080
		// (Invoke) Token: 0x06003B37 RID: 15159
		private delegate void WarmUpDelegate(IntPtr @this);

		// Token: 0x02000C09 RID: 3081
		// (Invoke) Token: 0x06003B39 RID: 15161
		private delegate void Internal_CreateDelegate(IntPtr svc);
	}
}
