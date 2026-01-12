using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000004 RID: 4
	public static class Binder : Object
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002348 File Offset: 0x00000548
		[CallerCount(68)]
		[CachedScanResults(RefRangeStart = 959252, RefRangeEnd = 959320, XrefRangeStart = 959242, XrefRangeEnd = 959252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder BinaryOperation(CSharpBinderFlags flags, ExpressionType operation, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_BinaryOperation_Public_Static_CallSiteBinder_CSharpBinderFlags_ExpressionType_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000023E4 File Offset: 0x000005E4
		[CallerCount(48)]
		[CachedScanResults(RefRangeStart = 959327, RefRangeEnd = 959375, XrefRangeStart = 959320, XrefRangeEnd = 959327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder Convert(CSharpBinderFlags flags, Type type, Type context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_Convert_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002470 File Offset: 0x00000670
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 959388, RefRangeEnd = 959389, XrefRangeStart = 959375, XrefRangeEnd = 959388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder GetIndex(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_GetIndex_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024FC File Offset: 0x000006FC
		[CallerCount(95)]
		[CachedScanResults(RefRangeStart = 959393, RefRangeEnd = 959488, XrefRangeStart = 959389, XrefRangeEnd = 959393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder GetMember(CSharpBinderFlags flags, string name, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_GetMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025A0 File Offset: 0x000007A0
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 959504, RefRangeEnd = 959534, XrefRangeStart = 959488, XrefRangeEnd = 959504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder InvokeMember(CSharpBinderFlags flags, string name, IEnumerable<Type> typeArguments, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_InvokeMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_IEnumerable_1_Type_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000265C File Offset: 0x0000085C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 959544, RefRangeEnd = 959545, XrefRangeStart = 959534, XrefRangeEnd = 959544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder InvokeConstructor(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_InvokeConstructor_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026E8 File Offset: 0x000008E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959545, XrefRangeEnd = 959558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder SetIndex(CSharpBinderFlags flags, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_SetIndex_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002774 File Offset: 0x00000974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959558, XrefRangeEnd = 959568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder SetMember(CSharpBinderFlags flags, string name, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_SetMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002818 File Offset: 0x00000A18
		[CallerCount(67)]
		[CachedScanResults(RefRangeStart = 959578, RefRangeEnd = 959645, XrefRangeStart = 959568, XrefRangeEnd = 959578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallSiteBinder UnaryOperation(CSharpBinderFlags flags, ExpressionType operation, Type context, IEnumerable<CSharpArgumentInfo> argumentInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref operation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Binder.NativeMethodInfoPtr_UnaryOperation_Public_Static_CallSiteBinder_CSharpBinderFlags_ExpressionType_Type_IEnumerable_1_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder>(intPtr3) : null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000028B4 File Offset: 0x00000AB4
		// Note: this type is marked as 'beforefieldinit'.
		static Binder()
		{
			Il2CppClassPointerStore<Binder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "Binder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Binder>.NativeClassPtr);
			Binder.NativeMethodInfoPtr_BinaryOperation_Public_Static_CallSiteBinder_CSharpBinderFlags_ExpressionType_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663299);
			Binder.NativeMethodInfoPtr_Convert_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663300);
			Binder.NativeMethodInfoPtr_GetIndex_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663301);
			Binder.NativeMethodInfoPtr_GetMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663302);
			Binder.NativeMethodInfoPtr_InvokeMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_IEnumerable_1_Type_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663303);
			Binder.NativeMethodInfoPtr_InvokeConstructor_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663304);
			Binder.NativeMethodInfoPtr_SetIndex_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663305);
			Binder.NativeMethodInfoPtr_SetMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663306);
			Binder.NativeMethodInfoPtr_UnaryOperation_Public_Static_CallSiteBinder_CSharpBinderFlags_ExpressionType_Type_IEnumerable_1_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Binder>.NativeClassPtr, 100663307);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000020F4 File Offset: 0x000002F4
		public Binder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_BinaryOperation_Public_Static_CallSiteBinder_CSharpBinderFlags_ExpressionType_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_Type_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_GetIndex_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_GetMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_InvokeMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_IEnumerable_1_Type_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_InvokeConstructor_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_SetIndex_Public_Static_CallSiteBinder_CSharpBinderFlags_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_SetMember_Public_Static_CallSiteBinder_CSharpBinderFlags_String_Type_IEnumerable_1_CSharpArgumentInfo_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_UnaryOperation_Public_Static_CallSiteBinder_CSharpBinderFlags_ExpressionType_Type_IEnumerable_1_CSharpArgumentInfo_0;
	}
}
