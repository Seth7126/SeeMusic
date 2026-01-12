using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x0200021A RID: 538
	[Serializable]
	[StructLayout(2)]
	public struct RuntimeTypeHandle
	{
		// Token: 0x06001A83 RID: 6787 RVA: 0x000A0900 File Offset: 0x0009EB00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1285683, RefRangeEnd = 1285689, XrefRangeStart = 1285683, XrefRangeEnd = 1285683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeTypeHandle(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr__ctor_Internal_Void_RuntimeType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000A094C File Offset: 0x0009EB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285689, XrefRangeEnd = 1285702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeTypeHandle(SerializationInfo info, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x000A09B4 File Offset: 0x0009EBB4
		public unsafe IntPtr Value
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_get_Value_Public_get_IntPtr_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000A09F8 File Offset: 0x0009EBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285702, XrefRangeEnd = 1285719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000A0A60 File Offset: 0x0009EC60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285719, XrefRangeEnd = 1285730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000A0AB8 File Offset: 0x0009ECB8
		[CallerCount(132)]
		[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000A0AFC File Offset: 0x0009ECFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285731, RefRangeEnd = 1285732, XrefRangeStart = 1285730, XrefRangeEnd = 1285731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeAttributes GetAttributes(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetAttributes_Internal_Static_TypeAttributes_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x000A0B54 File Offset: 0x0009ED54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285733, RefRangeEnd = 1285734, XrefRangeStart = 1285732, XrefRangeEnd = 1285733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMetadataToken(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetMetadataToken_Private_Static_Int32_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x000A0BAC File Offset: 0x0009EDAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285733, RefRangeEnd = 1285734, XrefRangeStart = 1285733, XrefRangeEnd = 1285734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetToken(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetToken_Internal_Static_Int32_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x000A0C04 File Offset: 0x0009EE04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285735, RefRangeEnd = 1285736, XrefRangeStart = 1285734, XrefRangeEnd = 1285735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetGenericTypeDefinition_impl(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetGenericTypeDefinition_impl_Private_Static_Type_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000A0C64 File Offset: 0x0009EE64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285735, RefRangeEnd = 1285736, XrefRangeStart = 1285735, XrefRangeEnd = 1285736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetGenericTypeDefinition(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetGenericTypeDefinition_Internal_Static_Type_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000A0CC4 File Offset: 0x0009EEC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285737, RefRangeEnd = 1285738, XrefRangeStart = 1285736, XrefRangeEnd = 1285737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrimitive(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsPrimitive_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000A0D1C File Offset: 0x0009EF1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285739, RefRangeEnd = 1285740, XrefRangeStart = 1285738, XrefRangeEnd = 1285739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsByRef(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsByRef_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000A0D74 File Offset: 0x0009EF74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285741, RefRangeEnd = 1285742, XrefRangeStart = 1285740, XrefRangeEnd = 1285741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPointer(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsPointer_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x000A0DCC File Offset: 0x0009EFCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285743, RefRangeEnd = 1285744, XrefRangeStart = 1285742, XrefRangeEnd = 1285743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsArray(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsArray_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x000A0E24 File Offset: 0x0009F024
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285745, RefRangeEnd = 1285746, XrefRangeStart = 1285744, XrefRangeEnd = 1285745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSzArray(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsSzArray_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000A0E7C File Offset: 0x0009F07C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285747, RefRangeEnd = 1285748, XrefRangeStart = 1285746, XrefRangeEnd = 1285747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasElementType(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_HasElementType_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x000A0ED4 File Offset: 0x0009F0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285748, XrefRangeEnd = 1285749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CorElementType GetCorElementType(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetCorElementType_Internal_Static_CorElementType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000A0F2C File Offset: 0x0009F12C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285750, RefRangeEnd = 1285751, XrefRangeStart = 1285749, XrefRangeEnd = 1285750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasInstantiation(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_HasInstantiation_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x000A0F84 File Offset: 0x0009F184
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562471, XrefRangeEnd = 562472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsComObject(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsComObject_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000A0FDC File Offset: 0x0009F1DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285752, RefRangeEnd = 1285753, XrefRangeStart = 1285751, XrefRangeEnd = 1285752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInstanceOfType(RuntimeType type, Object o)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsInstanceOfType_Internal_Static_Boolean_RuntimeType_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x000A104C File Offset: 0x0009F24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285753, XrefRangeEnd = 1285754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasReferences(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_HasReferences_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x000A10A4 File Offset: 0x0009F2A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285754, RefRangeEnd = 1285755, XrefRangeStart = 1285754, XrefRangeEnd = 1285754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsComObject(RuntimeType type, bool isGenericCOM)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isGenericCOM;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsComObject_Internal_Static_Boolean_RuntimeType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x000A1110 File Offset: 0x0009F310
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285762, RefRangeEnd = 1285763, XrefRangeStart = 1285755, XrefRangeEnd = 1285762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsContextful(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsContextful_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x000A1168 File Offset: 0x0009F368
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEquivalentTo(RuntimeType rtType1, RuntimeType rtType2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rtType1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rtType2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsEquivalentTo_Internal_Static_Boolean_RuntimeType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x000A11D8 File Offset: 0x0009F3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285763, XrefRangeEnd = 1285764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInterface(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsInterface_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x000A1230 File Offset: 0x0009F430
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285765, RefRangeEnd = 1285766, XrefRangeStart = 1285764, XrefRangeEnd = 1285765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetArrayRank(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetArrayRank_Internal_Static_Int32_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x000A1288 File Offset: 0x0009F488
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1285767, RefRangeEnd = 1285769, XrefRangeStart = 1285766, XrefRangeEnd = 1285767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeAssembly GetAssembly(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetAssembly_Internal_Static_RuntimeAssembly_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeAssembly>(intPtr3) : null;
			}
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x000A12E8 File Offset: 0x0009F4E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285770, RefRangeEnd = 1285771, XrefRangeStart = 1285769, XrefRangeEnd = 1285770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeType GetElementType(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetElementType_Internal_Static_RuntimeType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
			}
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x000A1348 File Offset: 0x0009F548
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1285772, RefRangeEnd = 1285778, XrefRangeStart = 1285771, XrefRangeEnd = 1285772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeModule GetModule(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetModule_Internal_Static_RuntimeModule_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeModule>(intPtr3) : null;
			}
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x000A13A8 File Offset: 0x0009F5A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1285779, RefRangeEnd = 1285781, XrefRangeStart = 1285778, XrefRangeEnd = 1285779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericVariable(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsGenericVariable_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x000A1400 File Offset: 0x0009F600
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285782, RefRangeEnd = 1285783, XrefRangeStart = 1285781, XrefRangeEnd = 1285782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeType GetBaseType(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetBaseType_Internal_Static_RuntimeType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
			}
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000A1460 File Offset: 0x0009F660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285784, RefRangeEnd = 1285785, XrefRangeStart = 1285783, XrefRangeEnd = 1285784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanCastTo(RuntimeType type, RuntimeType target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_CanCastTo_Internal_Static_Boolean_RuntimeType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000A14D0 File Offset: 0x0009F6D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285785, XrefRangeEnd = 1285786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool type_is_assignable_from(Type a, Type b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_type_is_assignable_from_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000A1540 File Offset: 0x0009F740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285787, RefRangeEnd = 1285788, XrefRangeStart = 1285786, XrefRangeEnd = 1285787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGenericTypeDefinition(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsGenericTypeDefinition_Internal_Static_Boolean_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000A1598 File Offset: 0x0009F798
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1285789, RefRangeEnd = 1285792, XrefRangeStart = 1285788, XrefRangeEnd = 1285789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetGenericParameterInfo(RuntimeType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetGenericParameterInfo_Internal_Static_IntPtr_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000A15F0 File Offset: 0x0009F7F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285794, RefRangeEnd = 1285795, XrefRangeStart = 1285792, XrefRangeEnd = 1285794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSubclassOf(RuntimeType childType, RuntimeType baseType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(childType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_IsSubclassOf_Internal_Static_Boolean_RuntimeType_RuntimeType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x000A1660 File Offset: 0x0009F860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285795, XrefRangeEnd = 1285796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool is_subclass_of(IntPtr childType, IntPtr baseType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref childType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_is_subclass_of_Internal_Static_Boolean_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x000A16C8 File Offset: 0x0009F8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1285796, XrefRangeEnd = 1285797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeType internal_from_name(string name, ref StackCrawlMark stackMark, Assembly callerAssembly, bool throwOnError, bool ignoreCase, bool reflectionOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callerAssembly);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reflectionOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_internal_from_name_Private_Static_RuntimeType_String_byref_StackCrawlMark_Assembly_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000A178C File Offset: 0x0009F98C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1285812, RefRangeEnd = 1285813, XrefRangeStart = 1285797, XrefRangeEnd = 1285812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeType GetTypeByName(string typeName, bool throwOnError, bool ignoreCase, bool reflectionOnly, ref StackCrawlMark stackMark, bool loadTypeFromPartialName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reflectionOnly;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadTypeFromPartialName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeTypeHandle.NativeMethodInfoPtr_GetTypeByName_Internal_Static_RuntimeType_String_Boolean_Boolean_Boolean_byref_StackCrawlMark_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr3) : null;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000A184C File Offset: 0x0009FA4C
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeTypeHandle()
		{
			Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "RuntimeTypeHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr);
			RuntimeTypeHandle.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, "value");
			RuntimeTypeHandle.NativeMethodInfoPtr__ctor_Internal_Void_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667429);
			RuntimeTypeHandle.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667430);
			RuntimeTypeHandle.NativeMethodInfoPtr_get_Value_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667431);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667432);
			RuntimeTypeHandle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667433);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667434);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetAttributes_Internal_Static_TypeAttributes_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667435);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetMetadataToken_Private_Static_Int32_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667436);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetToken_Internal_Static_Int32_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667437);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetGenericTypeDefinition_impl_Private_Static_Type_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667438);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetGenericTypeDefinition_Internal_Static_Type_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667439);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsPrimitive_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667440);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsByRef_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667441);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsPointer_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667442);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsArray_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667443);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsSzArray_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667444);
			RuntimeTypeHandle.NativeMethodInfoPtr_HasElementType_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667445);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetCorElementType_Internal_Static_CorElementType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667446);
			RuntimeTypeHandle.NativeMethodInfoPtr_HasInstantiation_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667447);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsComObject_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667448);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsInstanceOfType_Internal_Static_Boolean_RuntimeType_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667449);
			RuntimeTypeHandle.NativeMethodInfoPtr_HasReferences_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667450);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsComObject_Internal_Static_Boolean_RuntimeType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667451);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsContextful_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667452);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsEquivalentTo_Internal_Static_Boolean_RuntimeType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667453);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsInterface_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667454);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetArrayRank_Internal_Static_Int32_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667455);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetAssembly_Internal_Static_RuntimeAssembly_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667456);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetElementType_Internal_Static_RuntimeType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667457);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetModule_Internal_Static_RuntimeModule_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667458);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsGenericVariable_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667459);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetBaseType_Internal_Static_RuntimeType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667460);
			RuntimeTypeHandle.NativeMethodInfoPtr_CanCastTo_Internal_Static_Boolean_RuntimeType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667461);
			RuntimeTypeHandle.NativeMethodInfoPtr_type_is_assignable_from_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667462);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsGenericTypeDefinition_Internal_Static_Boolean_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667463);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetGenericParameterInfo_Internal_Static_IntPtr_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667464);
			RuntimeTypeHandle.NativeMethodInfoPtr_IsSubclassOf_Internal_Static_Boolean_RuntimeType_RuntimeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667465);
			RuntimeTypeHandle.NativeMethodInfoPtr_is_subclass_of_Internal_Static_Boolean_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667466);
			RuntimeTypeHandle.NativeMethodInfoPtr_internal_from_name_Private_Static_RuntimeType_String_byref_StackCrawlMark_Assembly_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667467);
			RuntimeTypeHandle.NativeMethodInfoPtr_GetTypeByName_Internal_Static_RuntimeType_String_Boolean_Boolean_Boolean_byref_StackCrawlMark_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, 100667468);
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000A1BB0 File Offset: 0x0009FDB0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeTypeHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x04001871 RID: 6257
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04001872 RID: 6258
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RuntimeType_0;

		// Token: 0x04001873 RID: 6259
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001874 RID: 6260
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_IntPtr_0;

		// Token: 0x04001875 RID: 6261
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001876 RID: 6262
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001877 RID: 6263
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001878 RID: 6264
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Internal_Static_TypeAttributes_RuntimeType_0;

		// Token: 0x04001879 RID: 6265
		private static readonly IntPtr NativeMethodInfoPtr_GetMetadataToken_Private_Static_Int32_RuntimeType_0;

		// Token: 0x0400187A RID: 6266
		private static readonly IntPtr NativeMethodInfoPtr_GetToken_Internal_Static_Int32_RuntimeType_0;

		// Token: 0x0400187B RID: 6267
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericTypeDefinition_impl_Private_Static_Type_RuntimeType_0;

		// Token: 0x0400187C RID: 6268
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericTypeDefinition_Internal_Static_Type_RuntimeType_0;

		// Token: 0x0400187D RID: 6269
		private static readonly IntPtr NativeMethodInfoPtr_IsPrimitive_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x0400187E RID: 6270
		private static readonly IntPtr NativeMethodInfoPtr_IsByRef_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x0400187F RID: 6271
		private static readonly IntPtr NativeMethodInfoPtr_IsPointer_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001880 RID: 6272
		private static readonly IntPtr NativeMethodInfoPtr_IsArray_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001881 RID: 6273
		private static readonly IntPtr NativeMethodInfoPtr_IsSzArray_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001882 RID: 6274
		private static readonly IntPtr NativeMethodInfoPtr_HasElementType_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001883 RID: 6275
		private static readonly IntPtr NativeMethodInfoPtr_GetCorElementType_Internal_Static_CorElementType_RuntimeType_0;

		// Token: 0x04001884 RID: 6276
		private static readonly IntPtr NativeMethodInfoPtr_HasInstantiation_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001885 RID: 6277
		private static readonly IntPtr NativeMethodInfoPtr_IsComObject_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001886 RID: 6278
		private static readonly IntPtr NativeMethodInfoPtr_IsInstanceOfType_Internal_Static_Boolean_RuntimeType_Object_0;

		// Token: 0x04001887 RID: 6279
		private static readonly IntPtr NativeMethodInfoPtr_HasReferences_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001888 RID: 6280
		private static readonly IntPtr NativeMethodInfoPtr_IsComObject_Internal_Static_Boolean_RuntimeType_Boolean_0;

		// Token: 0x04001889 RID: 6281
		private static readonly IntPtr NativeMethodInfoPtr_IsContextful_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x0400188A RID: 6282
		private static readonly IntPtr NativeMethodInfoPtr_IsEquivalentTo_Internal_Static_Boolean_RuntimeType_RuntimeType_0;

		// Token: 0x0400188B RID: 6283
		private static readonly IntPtr NativeMethodInfoPtr_IsInterface_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x0400188C RID: 6284
		private static readonly IntPtr NativeMethodInfoPtr_GetArrayRank_Internal_Static_Int32_RuntimeType_0;

		// Token: 0x0400188D RID: 6285
		private static readonly IntPtr NativeMethodInfoPtr_GetAssembly_Internal_Static_RuntimeAssembly_RuntimeType_0;

		// Token: 0x0400188E RID: 6286
		private static readonly IntPtr NativeMethodInfoPtr_GetElementType_Internal_Static_RuntimeType_RuntimeType_0;

		// Token: 0x0400188F RID: 6287
		private static readonly IntPtr NativeMethodInfoPtr_GetModule_Internal_Static_RuntimeModule_RuntimeType_0;

		// Token: 0x04001890 RID: 6288
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericVariable_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001891 RID: 6289
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseType_Internal_Static_RuntimeType_RuntimeType_0;

		// Token: 0x04001892 RID: 6290
		private static readonly IntPtr NativeMethodInfoPtr_CanCastTo_Internal_Static_Boolean_RuntimeType_RuntimeType_0;

		// Token: 0x04001893 RID: 6291
		private static readonly IntPtr NativeMethodInfoPtr_type_is_assignable_from_Private_Static_Boolean_Type_Type_0;

		// Token: 0x04001894 RID: 6292
		private static readonly IntPtr NativeMethodInfoPtr_IsGenericTypeDefinition_Internal_Static_Boolean_RuntimeType_0;

		// Token: 0x04001895 RID: 6293
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericParameterInfo_Internal_Static_IntPtr_RuntimeType_0;

		// Token: 0x04001896 RID: 6294
		private static readonly IntPtr NativeMethodInfoPtr_IsSubclassOf_Internal_Static_Boolean_RuntimeType_RuntimeType_0;

		// Token: 0x04001897 RID: 6295
		private static readonly IntPtr NativeMethodInfoPtr_is_subclass_of_Internal_Static_Boolean_IntPtr_IntPtr_0;

		// Token: 0x04001898 RID: 6296
		private static readonly IntPtr NativeMethodInfoPtr_internal_from_name_Private_Static_RuntimeType_String_byref_StackCrawlMark_Assembly_Boolean_Boolean_Boolean_0;

		// Token: 0x04001899 RID: 6297
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeByName_Internal_Static_RuntimeType_String_Boolean_Boolean_Boolean_byref_StackCrawlMark_Boolean_0;

		// Token: 0x0400189A RID: 6298
		[FieldOffset(0)]
		public IntPtr value;
	}
}
