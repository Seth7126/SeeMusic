using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProLiveCamera
{
	// Token: 0x02000093 RID: 147
	public class AVProLiveCameraMaterialApply : MonoBehaviour
	{
		// Token: 0x06001AB5 RID: 6837 RVA: 0x00098364 File Offset: 0x00096564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71334, XrefRangeEnd = 71341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Material_PDM_0(Material param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_Material_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000983C0 File Offset: 0x000965C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00098404 File Offset: 0x00096604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00098448 File Offset: 0x00096648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71341, XrefRangeEnd = 71346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_0(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000984A4 File Offset: 0x000966A4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material Method_Public_Material_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000984FC File Offset: 0x000966FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71346, XrefRangeEnd = 71351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_0(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00098558 File Offset: 0x00096758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Awake_Private_Void_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x0009859C File Offset: 0x0009679C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71351, XrefRangeEnd = 71352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000985E0 File Offset: 0x000967E0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AVProLiveCamera Method_Public_AVProLiveCamera_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_AVProLiveCamera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AVProLiveCamera>(intPtr3) : null;
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00098638 File Offset: 0x00096838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_1(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00098694 File Offset: 0x00096894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71352, XrefRangeEnd = 71357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_2(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000986F0 File Offset: 0x000968F0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material Method_Public_Material_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x00098A24 File Offset: 0x00096C24
		// (set) Token: 0x06001AC1 RID: 6849 RVA: 0x00098748 File Offset: 0x00096948
		public unsafe AVProLiveCamera prop_AVProLiveCamera_0
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_get_LiveCamera_Public_get_AVProLiveCamera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AVProLiveCamera>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71357, XrefRangeEnd = 71363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_set_LiveCamera_Public_set_Void_AVProLiveCamera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000987A4 File Offset: 0x000969A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71363, XrefRangeEnd = 71369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AVProLiveCamera_PDM_0(AVProLiveCamera param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00098800 File Offset: 0x00096A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71369, XrefRangeEnd = 71376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Material_PDM_1(Material param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_Material_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0009885C File Offset: 0x00096A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000988A0 File Offset: 0x00096AA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71388, RefRangeEnd = 71391, XrefRangeStart = 71376, XrefRangeEnd = 71388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000988E4 File Offset: 0x00096AE4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 71409, RefRangeEnd = 71425, XrefRangeStart = 71391, XrefRangeEnd = 71409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Texture_0(Texture param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x00098940 File Offset: 0x00096B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71425, XrefRangeEnd = 71430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_3(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0009899C File Offset: 0x00096B9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 71442, RefRangeEnd = 71446, XrefRangeStart = 71430, XrefRangeEnd = 71442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000989E0 File Offset: 0x00096BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00098A7C File Offset: 0x00096C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71446, XrefRangeEnd = 71451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AVProLiveCameraMaterialApply()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x00098AC8 File Offset: 0x00096CC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Public_String_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x00098B14 File Offset: 0x00096D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71451, XrefRangeEnd = 71457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AVProLiveCamera_PDM_1(AVProLiveCamera param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x00098B70 File Offset: 0x00096D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x00098BB4 File Offset: 0x00096DB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71469, RefRangeEnd = 71472, XrefRangeStart = 71457, XrefRangeEnd = 71469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00098BF8 File Offset: 0x00096DF8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Method_Public_String_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_String_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00098C44 File Offset: 0x00096E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00098C88 File Offset: 0x00096E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71472, XrefRangeEnd = 71478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AVProLiveCamera_PDM_2(AVProLiveCamera param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x0009913C File Offset: 0x0009733C
		// (set) Token: 0x06001AD3 RID: 6867 RVA: 0x00098CE4 File Offset: 0x00096EE4
		public unsafe Material prop_Material_0
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_get_Material_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 71485, RefRangeEnd = 71486, XrefRangeStart = 71478, XrefRangeEnd = 71485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_set_Material_Public_set_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00098D40 File Offset: 0x00096F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_OnDisable_Private_Void_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00098D84 File Offset: 0x00096F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71486, XrefRangeEnd = 71492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AVProLiveCamera_PDM_3(AVProLiveCamera param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x00098DE0 File Offset: 0x00096FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x00098E24 File Offset: 0x00097024
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 71510, RefRangeEnd = 71514, XrefRangeStart = 71492, XrefRangeEnd = 71510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Texture_PDM_0(Texture param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_Texture_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x00098E80 File Offset: 0x00097080
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 71526, RefRangeEnd = 71533, XrefRangeStart = 71514, XrefRangeEnd = 71526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Update_Private_Void_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00098EC4 File Offset: 0x000970C4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material Method_Public_Material_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x00098F1C File Offset: 0x0009711C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00098F60 File Offset: 0x00097160
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material Method_Public_Material_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x00098FB8 File Offset: 0x000971B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00098FFC File Offset: 0x000971FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00099040 File Offset: 0x00097240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71533, XrefRangeEnd = 71539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AVProLiveCamera_PDM_4(AVProLiveCamera param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x0009909C File Offset: 0x0009729C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71539, XrefRangeEnd = 71545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AVProLiveCamera_PDM_5(AVProLiveCamera param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x000990F8 File Offset: 0x000972F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71545, XrefRangeEnd = 71546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x00099194 File Offset: 0x00097394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 71546, XrefRangeEnd = 71553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Material_PDM_2(Material param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_Material_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x000991F0 File Offset: 0x000973F0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material Method_Public_Material_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x00099248 File Offset: 0x00097448
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x00099294 File Offset: 0x00097494
		public unsafe string prop_String_0
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_get_TexturePropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_set_TexturePropertyName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x000992F0 File Offset: 0x000974F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x00099334 File Offset: 0x00097534
		// Note: this type is marked as 'beforefieldinit'.
		static AVProLiveCameraMaterialApply()
		{
			Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "RenderHeads.Media.AVProLiveCamera", "AVProLiveCameraMaterialApply");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr);
			AVProLiveCameraMaterialApply.NativeFieldInfoPtr__liveCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, "_liveCamera");
			AVProLiveCameraMaterialApply.NativeFieldInfoPtr__material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, "_material");
			AVProLiveCameraMaterialApply.NativeFieldInfoPtr__texturePropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, "_texturePropertyName");
			AVProLiveCameraMaterialApply.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, "NMJOKKADNLJ");
			AVProLiveCameraMaterialApply.NativeFieldInfoPtr_field_Private_Texture_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, "KCEMDNNILGP");
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_Material_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667802);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667803);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667804);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667805);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667806);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667807);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Awake_Private_Void_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667808);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667809);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_AVProLiveCamera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667810);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667811);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667812);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667813);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_set_LiveCamera_Public_set_Void_AVProLiveCamera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667814);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667815);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_Material_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667816);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667817);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667818);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667819);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667820);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667821);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667822);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_get_LiveCamera_Public_get_AVProLiveCamera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667823);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667824);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667825);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667826);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667827);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667828);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_String_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667829);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667830);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667831);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_set_Material_Public_set_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667832);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_OnDisable_Private_Void_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667833);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667834);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667835);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_Texture_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667836);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Update_Private_Void_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667837);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667838);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667839);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667840);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667841);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667842);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667843);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667844);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667845);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_get_Material_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667846);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Void_Material_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667847);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Public_Material_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667848);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_get_TexturePropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667849);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_set_TexturePropertyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667850);
			AVProLiveCameraMaterialApply.NativeMethodInfoPtr_Method_Private_Void_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AVProLiveCameraMaterialApply>.NativeClassPtr, 100667851);
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x000057FC File Offset: 0x000039FC
		public AVProLiveCameraMaterialApply(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x000997B0 File Offset: 0x000979B0
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x000997E4 File Offset: 0x000979E4
		public unsafe AVProLiveCamera _liveCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr__liveCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AVProLiveCamera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr__liveCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001AEB RID: 6891 RVA: 0x0009980C File Offset: 0x00097A0C
		// (set) Token: 0x06001AEC RID: 6892 RVA: 0x00099840 File Offset: 0x00097A40
		public unsafe Material _material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr__material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr__material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00099868 File Offset: 0x00097A68
		// (set) Token: 0x06001AEE RID: 6894 RVA: 0x00099891 File Offset: 0x00097A91
		public unsafe string _texturePropertyName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr__texturePropertyName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr__texturePropertyName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x000998B8 File Offset: 0x00097AB8
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x000998E0 File Offset: 0x00097AE0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x00099904 File Offset: 0x00097B04
		// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00099938 File Offset: 0x00097B38
		public unsafe Texture field_Private_Texture_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr_field_Private_Texture_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AVProLiveCameraMaterialApply.NativeFieldInfoPtr_field_Private_Texture_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400162E RID: 5678
		private static readonly IntPtr NativeFieldInfoPtr__liveCamera;

		// Token: 0x0400162F RID: 5679
		private static readonly IntPtr NativeFieldInfoPtr__material;

		// Token: 0x04001630 RID: 5680
		private static readonly IntPtr NativeFieldInfoPtr__texturePropertyName;

		// Token: 0x04001631 RID: 5681
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001632 RID: 5682
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Texture_0;

		// Token: 0x04001633 RID: 5683
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Material_PDM_0;

		// Token: 0x04001634 RID: 5684
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x04001635 RID: 5685
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

		// Token: 0x04001636 RID: 5686
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

		// Token: 0x04001637 RID: 5687
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Material_0;

		// Token: 0x04001638 RID: 5688
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_0;

		// Token: 0x04001639 RID: 5689
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_12;

		// Token: 0x0400163A RID: 5690
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

		// Token: 0x0400163B RID: 5691
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AVProLiveCamera_0;

		// Token: 0x0400163C RID: 5692
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_1;

		// Token: 0x0400163D RID: 5693
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_2;

		// Token: 0x0400163E RID: 5694
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Material_1;

		// Token: 0x0400163F RID: 5695
		private static readonly IntPtr NativeMethodInfoPtr_set_LiveCamera_Public_set_Void_AVProLiveCamera_0;

		// Token: 0x04001640 RID: 5696
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_0;

		// Token: 0x04001641 RID: 5697
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Material_PDM_1;

		// Token: 0x04001642 RID: 5698
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_3;

		// Token: 0x04001643 RID: 5699
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x04001644 RID: 5700
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture_0;

		// Token: 0x04001645 RID: 5701
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_3;

		// Token: 0x04001646 RID: 5702
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x04001647 RID: 5703
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_4;

		// Token: 0x04001648 RID: 5704
		private static readonly IntPtr NativeMethodInfoPtr_get_LiveCamera_Public_get_AVProLiveCamera_0;

		// Token: 0x04001649 RID: 5705
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400164A RID: 5706
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_0;

		// Token: 0x0400164B RID: 5707
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_1;

		// Token: 0x0400164C RID: 5708
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_5;

		// Token: 0x0400164D RID: 5709
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x0400164E RID: 5710
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_1;

		// Token: 0x0400164F RID: 5711
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_6;

		// Token: 0x04001650 RID: 5712
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_2;

		// Token: 0x04001651 RID: 5713
		private static readonly IntPtr NativeMethodInfoPtr_set_Material_Public_set_Void_Material_0;

		// Token: 0x04001652 RID: 5714
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_12;

		// Token: 0x04001653 RID: 5715
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_3;

		// Token: 0x04001654 RID: 5716
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_7;

		// Token: 0x04001655 RID: 5717
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Texture_PDM_0;

		// Token: 0x04001656 RID: 5718
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_12;

		// Token: 0x04001657 RID: 5719
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Material_2;

		// Token: 0x04001658 RID: 5720
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_8;

		// Token: 0x04001659 RID: 5721
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Material_3;

		// Token: 0x0400165A RID: 5722
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_9;

		// Token: 0x0400165B RID: 5723
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_10;

		// Token: 0x0400165C RID: 5724
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_4;

		// Token: 0x0400165D RID: 5725
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AVProLiveCamera_PDM_5;

		// Token: 0x0400165E RID: 5726
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

		// Token: 0x0400165F RID: 5727
		private static readonly IntPtr NativeMethodInfoPtr_get_Material_Public_get_Material_0;

		// Token: 0x04001660 RID: 5728
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Material_PDM_2;

		// Token: 0x04001661 RID: 5729
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Material_4;

		// Token: 0x04001662 RID: 5730
		private static readonly IntPtr NativeMethodInfoPtr_get_TexturePropertyName_Public_get_String_0;

		// Token: 0x04001663 RID: 5731
		private static readonly IntPtr NativeMethodInfoPtr_set_TexturePropertyName_Public_set_Void_String_0;

		// Token: 0x04001664 RID: 5732
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_11;
	}
}
