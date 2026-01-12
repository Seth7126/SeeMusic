using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse.Core.Internal
{
	// Token: 0x0200013E RID: 318
	public class ParseObjectIdComparer : Object
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x0003DC80 File Offset: 0x0003BE80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027011, XrefRangeEnd = 1027020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool System_Collections_Generic_IEqualityComparer_System_Object__Equals(Object p1, Object p2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectIdComparer.NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__Equals_Private_Virtual_Final_New_Boolean_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0003DD00 File Offset: 0x0003BF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1027020, XrefRangeEnd = 1027024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetHashCode(Object p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectIdComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0003DD68 File Offset: 0x0003BF68
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseObjectIdComparer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseObjectIdComparer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectIdComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0003DDB4 File Offset: 0x0003BFB4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseObjectIdComparer()
		{
			Il2CppClassPointerStore<ParseObjectIdComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseObjectIdComparer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectIdComparer>.NativeClassPtr);
			ParseObjectIdComparer.NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__Equals_Private_Virtual_Final_New_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectIdComparer>.NativeClassPtr, 100664718);
			ParseObjectIdComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectIdComparer>.NativeClassPtr, 100664719);
			ParseObjectIdComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectIdComparer>.NativeClassPtr, 100664720);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00002409 File Offset: 0x00000609
		public ParseObjectIdComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEqualityComparer_System_Object__Equals_Private_Virtual_Final_New_Boolean_Object_Object_0;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
