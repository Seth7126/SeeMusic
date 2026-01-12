using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000E3 RID: 227
	public sealed class ElementInit : Object
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00031D9C File Offset: 0x0002FF9C
		public unsafe MethodInfo AddMethod
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementInit.NativeMethodInfoPtr_get_AddMethod_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00031DF4 File Offset: 0x0002FFF4
		public unsafe ReadOnlyCollection<Expression> Arguments
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementInit.NativeMethodInfoPtr_get_Arguments_Public_get_ReadOnlyCollection_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00031E4C File Offset: 0x0003004C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857430, XrefRangeEnd = 857434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GetArgument(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementInit.NativeMethodInfoPtr_GetArgument_Public_Virtual_Final_New_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00031EB4 File Offset: 0x000300B4
		public unsafe int ArgumentCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857434, XrefRangeEnd = 857446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementInit.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00031F04 File Offset: 0x00030104
		// Note: this type is marked as 'beforefieldinit'.
		static ElementInit()
		{
			Il2CppClassPointerStore<ElementInit>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ElementInit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ElementInit>.NativeClassPtr);
			ElementInit.NativeFieldInfoPtr_field_Private_MethodInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementInit>.NativeClassPtr, "<AddMethod>k__BackingField");
			ElementInit.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementInit>.NativeClassPtr, "<Arguments>k__BackingField");
			ElementInit.NativeMethodInfoPtr_get_AddMethod_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementInit>.NativeClassPtr, 100664213);
			ElementInit.NativeMethodInfoPtr_get_Arguments_Public_get_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementInit>.NativeClassPtr, 100664214);
			ElementInit.NativeMethodInfoPtr_GetArgument_Public_Virtual_Final_New_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementInit>.NativeClassPtr, 100664215);
			ElementInit.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementInit>.NativeClassPtr, 100664216);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00002075 File Offset: 0x00000275
		public ElementInit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00031FAC File Offset: 0x000301AC
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00031FE0 File Offset: 0x000301E0
		public unsafe MethodInfo field_Private_MethodInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementInit.NativeFieldInfoPtr_field_Private_MethodInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementInit.NativeFieldInfoPtr_field_Private_MethodInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00032008 File Offset: 0x00030208
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x0003203C File Offset: 0x0003023C
		public unsafe ReadOnlyCollection<Expression> field_Private_ReadOnlyCollection_1_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementInit.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementInit.NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodInfo_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlyCollection_1_Expression_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_get_AddMethod_Public_get_MethodInfo_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_get_Arguments_Public_get_ReadOnlyCollection_1_Expression_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_GetArgument_Public_Virtual_Final_New_Expression_Int32_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_Final_New_get_Int32_0;
	}
}
