using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200009D RID: 157
	public sealed class ExprMultiGet : ExprWithType
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x0002DD7C File Offset: 0x0002BF7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973162, RefRangeEnd = 973163, XrefRangeStart = 973159, XrefRangeEnd = 973162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprMultiGet(CType type, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, ExprMulti multi)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(multi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMultiGet.NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_ExprMulti_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x0002DE0C File Offset: 0x0002C00C
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x0002DE64 File Offset: 0x0002C064
		public unsafe ExprMulti OptionalMulti
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMultiGet.NativeMethodInfoPtr_get_OptionalMulti_Public_get_ExprMulti_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMulti>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMultiGet.NativeMethodInfoPtr_set_OptionalMulti_Public_set_Void_ExprMulti_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0002DEC0 File Offset: 0x0002C0C0
		// Note: this type is marked as 'beforefieldinit'.
		static ExprMultiGet()
		{
			Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprMultiGet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr);
			ExprMultiGet.NativeFieldInfoPtr_field_Private_ExprMulti_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr, "<OptionalMulti>k__BackingField");
			ExprMultiGet.NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_ExprMulti_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr, 100664335);
			ExprMultiGet.NativeMethodInfoPtr_get_OptionalMulti_Public_get_ExprMulti_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr, 100664336);
			ExprMultiGet.NativeMethodInfoPtr_set_OptionalMulti_Public_set_Void_ExprMulti_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMultiGet>.NativeClassPtr, 100664337);
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprMultiGet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0002DF40 File Offset: 0x0002C140
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x0002DF74 File Offset: 0x0002C174
		public unsafe ExprMulti field_Private_ExprMulti_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMultiGet.NativeFieldInfoPtr_field_Private_ExprMulti_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprMulti>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMultiGet.NativeFieldInfoPtr_field_Private_ExprMulti_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExprMulti_0;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_ExprMulti_0;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalMulti_Public_get_ExprMulti_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalMulti_Public_set_Void_ExprMulti_0;
	}
}
