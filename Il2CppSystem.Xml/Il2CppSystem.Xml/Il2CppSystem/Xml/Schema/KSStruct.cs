using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200015C RID: 348
	public class KSStruct : Object
	{
		// Token: 0x06001B86 RID: 7046 RVA: 0x00098738 File Offset: 0x00096938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523390, XrefRangeEnd = 523396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KSStruct(KeySequence ks, int dim)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KSStruct>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KSStruct.NativeMethodInfoPtr__ctor_Public_Void_KeySequence_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000987B0 File Offset: 0x000969B0
		// Note: this type is marked as 'beforefieldinit'.
		static KSStruct()
		{
			Il2CppClassPointerStore<KSStruct>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "KSStruct");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KSStruct>.NativeClassPtr);
			KSStruct.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KSStruct>.NativeClassPtr, "depth");
			KSStruct.NativeFieldInfoPtr_ks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KSStruct>.NativeClassPtr, "ks");
			KSStruct.NativeFieldInfoPtr_fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KSStruct>.NativeClassPtr, "fields");
			KSStruct.NativeMethodInfoPtr__ctor_Public_Void_KeySequence_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KSStruct>.NativeClassPtr, 100667134);
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x000021EC File Offset: 0x000003EC
		public KSStruct(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x00098830 File Offset: 0x00096A30
		// (set) Token: 0x06001B8A RID: 7050 RVA: 0x00098858 File Offset: 0x00096A58
		public unsafe int depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KSStruct.NativeFieldInfoPtr_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KSStruct.NativeFieldInfoPtr_depth)) = value;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x0009887C File Offset: 0x00096A7C
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x000988B0 File Offset: 0x00096AB0
		public unsafe KeySequence ks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KSStruct.NativeFieldInfoPtr_ks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeySequence>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KSStruct.NativeFieldInfoPtr_ks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x000988D8 File Offset: 0x00096AD8
		// (set) Token: 0x06001B8E RID: 7054 RVA: 0x0009890C File Offset: 0x00096B0C
		public unsafe Il2CppReferenceArray<LocatedActiveAxis> fields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KSStruct.NativeFieldInfoPtr_fields);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LocatedActiveAxis>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KSStruct.NativeFieldInfoPtr_fields), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001639 RID: 5689
		private static readonly IntPtr NativeFieldInfoPtr_depth;

		// Token: 0x0400163A RID: 5690
		private static readonly IntPtr NativeFieldInfoPtr_ks;

		// Token: 0x0400163B RID: 5691
		private static readonly IntPtr NativeFieldInfoPtr_fields;

		// Token: 0x0400163C RID: 5692
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_KeySequence_Int32_0;
	}
}
