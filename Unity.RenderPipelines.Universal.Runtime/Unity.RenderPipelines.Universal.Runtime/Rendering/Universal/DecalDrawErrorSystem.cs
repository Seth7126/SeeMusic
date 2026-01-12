using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000B3 RID: 179
	public class DecalDrawErrorSystem : DecalDrawSystem
	{
		// Token: 0x06000A6A RID: 2666 RVA: 0x00030B74 File Offset: 0x0002ED74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729331, RefRangeEnd = 729332, XrefRangeStart = 729328, XrefRangeEnd = 729331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalDrawErrorSystem(DecalEntityManager entityManager, DecalTechnique technique)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityManager);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref technique;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalDrawErrorSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_DecalTechnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00030BEC File Offset: 0x0002EDEC
		[CallerCount(0)]
		public unsafe override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalCachedChunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalDrawErrorSystem.NativeMethodInfoPtr_GetPassIndex_Protected_Virtual_Int32_DecalCachedChunk_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00030C60 File Offset: 0x0002EE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729332, XrefRangeEnd = 729334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Material GetMaterial(DecalEntityChunk decalEntityChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalEntityChunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecalDrawErrorSystem.NativeMethodInfoPtr_GetMaterial_Protected_Virtual_Material_DecalEntityChunk_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00030CD8 File Offset: 0x0002EED8
		// Note: this type is marked as 'beforefieldinit'.
		static DecalDrawErrorSystem()
		{
			Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalDrawErrorSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr);
			DecalDrawErrorSystem.NativeFieldInfoPtr_m_Technique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr, "m_Technique");
			DecalDrawErrorSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_DecalTechnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr, 100664376);
			DecalDrawErrorSystem.NativeMethodInfoPtr_GetPassIndex_Protected_Virtual_Int32_DecalCachedChunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr, 100664377);
			DecalDrawErrorSystem.NativeMethodInfoPtr_GetMaterial_Protected_Virtual_Material_DecalEntityChunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalDrawErrorSystem>.NativeClassPtr, 100664378);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0002FA4C File Offset: 0x0002DC4C
		public DecalDrawErrorSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x00030D58 File Offset: 0x0002EF58
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00030D80 File Offset: 0x0002EF80
		public unsafe DecalTechnique m_Technique
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalDrawErrorSystem.NativeFieldInfoPtr_m_Technique);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalDrawErrorSystem.NativeFieldInfoPtr_m_Technique)) = value;
			}
		}

		// Token: 0x040007BC RID: 1980
		private static readonly IntPtr NativeFieldInfoPtr_m_Technique;

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_DecalTechnique_0;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeMethodInfoPtr_GetPassIndex_Protected_Virtual_Int32_DecalCachedChunk_0;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterial_Protected_Virtual_Material_DecalEntityChunk_0;
	}
}
