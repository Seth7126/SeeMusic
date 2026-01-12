using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200005C RID: 92
	public sealed class ArgInfos : Object
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0001F3F4 File Offset: 0x0001D5F4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArgInfos()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArgInfos>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArgInfos.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001F440 File Offset: 0x0001D640
		// Note: this type is marked as 'beforefieldinit'.
		static ArgInfos()
		{
			Il2CppClassPointerStore<ArgInfos>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ArgInfos");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArgInfos>.NativeClassPtr);
			ArgInfos.NativeFieldInfoPtr_carg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgInfos>.NativeClassPtr, "carg");
			ArgInfos.NativeFieldInfoPtr_types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgInfos>.NativeClassPtr, "types");
			ArgInfos.NativeFieldInfoPtr_prgexpr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArgInfos>.NativeClassPtr, "prgexpr");
			ArgInfos.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArgInfos>.NativeClassPtr, 100663991);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000020F4 File Offset: 0x000002F4
		public ArgInfos(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0001F4C0 File Offset: 0x0001D6C0
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0001F4E8 File Offset: 0x0001D6E8
		public unsafe int carg
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfos.NativeFieldInfoPtr_carg);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfos.NativeFieldInfoPtr_carg)) = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0001F50C File Offset: 0x0001D70C
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0001F540 File Offset: 0x0001D740
		public unsafe TypeArray types
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfos.NativeFieldInfoPtr_types);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfos.NativeFieldInfoPtr_types), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0001F568 File Offset: 0x0001D768
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0001F59C File Offset: 0x0001D79C
		public unsafe List<Expr> prgexpr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfos.NativeFieldInfoPtr_prgexpr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Expr>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArgInfos.NativeFieldInfoPtr_prgexpr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeFieldInfoPtr_carg;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeFieldInfoPtr_types;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeFieldInfoPtr_prgexpr;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
