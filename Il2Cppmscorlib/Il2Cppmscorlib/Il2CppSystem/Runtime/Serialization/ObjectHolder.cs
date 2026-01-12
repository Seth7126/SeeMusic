using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C6 RID: 1222
	public sealed class ObjectHolder : Object
	{
		// Token: 0x06003B25 RID: 15141 RVA: 0x0014664C File Offset: 0x0014484C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328067, XrefRangeEnd = 1328074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolder(long objID)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr__ctor_Internal_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x001466AC File Offset: 0x001448AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328074, XrefRangeEnd = 1328103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolder(Object obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, Il2CppStructArray<int> arrayIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogate);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idOfContainingObj;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayIndex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr__ctor_Internal_Void_Object_Int64_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x00146794 File Offset: 0x00144994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328103, XrefRangeEnd = 1328114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolder(string obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, Il2CppStructArray<int> arrayIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogate);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idOfContainingObj;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayIndex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr__ctor_Internal_Void_String_Int64_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x0014687C File Offset: 0x00144A7C
		[CallerCount(0)]
		public unsafe void IncrementDescendentFixups(int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref amount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_IncrementDescendentFixups_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x001468D0 File Offset: 0x00144AD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328114, XrefRangeEnd = 1328116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DecrementFixupsRemaining(ObjectManager manager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(manager);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_DecrementFixupsRemaining_Internal_Void_ObjectManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x0014692C File Offset: 0x00144B2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1328116, RefRangeEnd = 1328118, XrefRangeStart = 1328116, XrefRangeEnd = 1328116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveDependency(long id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_RemoveDependency_Internal_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B2B RID: 15147 RVA: 0x00146980 File Offset: 0x00144B80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328118, XrefRangeEnd = 1328129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddFixup(FixupHolder fixup, ObjectManager manager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fixup);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(manager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_AddFixup_Internal_Void_FixupHolder_ObjectManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x001469F4 File Offset: 0x00144BF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328129, XrefRangeEnd = 1328131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDescendentDependencyChain(int amount, ObjectManager manager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref amount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(manager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_UpdateDescendentDependencyChain_Private_Void_Int32_ObjectManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x00146A60 File Offset: 0x00144C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328131, XrefRangeEnd = 1328145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDependency(long dependentObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dependentObject;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_AddDependency_Internal_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x00146AB4 File Offset: 0x00144CB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328158, RefRangeEnd = 1328159, XrefRangeStart = 1328145, XrefRangeEnd = 1328158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateData(Object obj, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainer, FieldInfo field, Il2CppStructArray<int> arrayIndex, ObjectManager manager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogate);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idOfContainer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayIndex);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(manager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_UpdateData_Internal_Void_Object_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_ObjectManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x00146B98 File Offset: 0x00144D98
		[CallerCount(0)]
		public unsafe void MarkForCompletionWhenAvailable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_MarkForCompletionWhenAvailable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x00146BDC File Offset: 0x00144DDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1328166, RefRangeEnd = 1328168, XrefRangeStart = 1328159, XrefRangeEnd = 1328166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFlags()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_SetFlags_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003B31 RID: 15153 RVA: 0x00146C20 File Offset: 0x00144E20
		// (set) Token: 0x06003B32 RID: 15154 RVA: 0x00146C70 File Offset: 0x00144E70
		public unsafe bool IsIncompleteObjectReference
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 521060, RefRangeEnd = 521063, XrefRangeStart = 521060, XrefRangeEnd = 521063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_IsIncompleteObjectReference_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_IsIncompleteObjectReference_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06003B33 RID: 15155 RVA: 0x00146CC4 File Offset: 0x00144EC4
		public unsafe bool RequiresDelayedFixup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_RequiresDelayedFixup_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003B34 RID: 15156 RVA: 0x00146D14 File Offset: 0x00144F14
		public unsafe bool RequiresValueTypeFixup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_RequiresValueTypeFixup_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003B35 RID: 15157 RVA: 0x00146D64 File Offset: 0x00144F64
		// (set) Token: 0x06003B36 RID: 15158 RVA: 0x00146DB4 File Offset: 0x00144FB4
		public unsafe bool ValueTypeFixupPerformed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_ValueTypeFixupPerformed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_ValueTypeFixupPerformed_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003B37 RID: 15159 RVA: 0x00146E08 File Offset: 0x00145008
		public unsafe bool HasISerializable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_HasISerializable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003B38 RID: 15160 RVA: 0x00146E58 File Offset: 0x00145058
		public unsafe bool HasSurrogate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_HasSurrogate_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06003B39 RID: 15161 RVA: 0x00146EA8 File Offset: 0x001450A8
		public unsafe bool CanSurrogatedObjectValueChange
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1328170, RefRangeEnd = 1328174, XrefRangeStart = 1328168, XrefRangeEnd = 1328170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_CanSurrogatedObjectValueChange_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003B3A RID: 15162 RVA: 0x00146EF8 File Offset: 0x001450F8
		public unsafe bool CanObjectValueChange
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_CanObjectValueChange_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003B3B RID: 15163 RVA: 0x00146F48 File Offset: 0x00145148
		public unsafe int DirectlyDependentObjects
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_DirectlyDependentObjects_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003B3C RID: 15164 RVA: 0x00146F98 File Offset: 0x00145198
		public unsafe int TotalDependentObjects
		{
			[CallerCount(148)]
			[CachedScanResults(RefRangeStart = 1304272, RefRangeEnd = 1304420, XrefRangeStart = 1304272, XrefRangeEnd = 1304420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_TotalDependentObjects_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003B3D RID: 15165 RVA: 0x00146FE8 File Offset: 0x001451E8
		// (set) Token: 0x06003B3E RID: 15166 RVA: 0x00147038 File Offset: 0x00145238
		public unsafe bool Reachable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_Reachable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_Reachable_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003B3F RID: 15167 RVA: 0x0014708C File Offset: 0x0014528C
		public unsafe bool TypeLoadExceptionReachable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_TypeLoadExceptionReachable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x001470DC File Offset: 0x001452DC
		// (set) Token: 0x06003B41 RID: 15169 RVA: 0x00147134 File Offset: 0x00145334
		public unsafe TypeLoadExceptionHolder TypeLoadException
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_TypeLoadException_Internal_get_TypeLoadExceptionHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeLoadExceptionHolder>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_TypeLoadException_Internal_set_Void_TypeLoadExceptionHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003B42 RID: 15170 RVA: 0x00147190 File Offset: 0x00145390
		public unsafe Object ObjectValue
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_ObjectValue_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x001471E8 File Offset: 0x001453E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1328180, RefRangeEnd = 1328183, XrefRangeStart = 1328174, XrefRangeEnd = 1328180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetObjectValue(Object obj, ObjectManager manager)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(manager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_SetObjectValue_Internal_Void_Object_ObjectManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003B44 RID: 15172 RVA: 0x0014725C File Offset: 0x0014545C
		// (set) Token: 0x06003B45 RID: 15173 RVA: 0x001472B4 File Offset: 0x001454B4
		public unsafe SerializationInfo SerializationInfo
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_SerializationInfo_Internal_get_SerializationInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_SerializationInfo_Internal_set_Void_SerializationInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003B46 RID: 15174 RVA: 0x00147310 File Offset: 0x00145510
		public unsafe ISerializationSurrogate Surrogate
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_Surrogate_Internal_get_ISerializationSurrogate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISerializationSurrogate>(intPtr3) : null;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06003B47 RID: 15175 RVA: 0x00147368 File Offset: 0x00145568
		// (set) Token: 0x06003B48 RID: 15176 RVA: 0x001473C0 File Offset: 0x001455C0
		public unsafe LongList DependentObjects
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_DependentObjects_Internal_get_LongList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LongList>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_DependentObjects_Internal_set_Void_LongList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06003B49 RID: 15177 RVA: 0x0014741C File Offset: 0x0014561C
		// (set) Token: 0x06003B4A RID: 15178 RVA: 0x0014746C File Offset: 0x0014566C
		public unsafe bool RequiresSerInfoFixup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_RequiresSerInfoFixup_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_set_RequiresSerInfoFixup_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003B4B RID: 15179 RVA: 0x001474C0 File Offset: 0x001456C0
		public unsafe ValueTypeFixupInfo ValueFixup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_ValueFixup_Internal_get_ValueTypeFixupInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValueTypeFixupInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06003B4C RID: 15180 RVA: 0x00147518 File Offset: 0x00145718
		public unsafe bool CompletelyFixed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_CompletelyFixed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06003B4D RID: 15181 RVA: 0x00147568 File Offset: 0x00145768
		public unsafe long ContainerID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolder.NativeMethodInfoPtr_get_ContainerID_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x001475B8 File Offset: 0x001457B8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectHolder()
		{
			Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "ObjectHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr);
			ObjectHolder.NativeFieldInfoPtr_m_object = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_object");
			ObjectHolder.NativeFieldInfoPtr_m_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_id");
			ObjectHolder.NativeFieldInfoPtr_m_missingElementsRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_missingElementsRemaining");
			ObjectHolder.NativeFieldInfoPtr_m_missingDecendents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_missingDecendents");
			ObjectHolder.NativeFieldInfoPtr_m_serInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_serInfo");
			ObjectHolder.NativeFieldInfoPtr_m_surrogate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_surrogate");
			ObjectHolder.NativeFieldInfoPtr_m_missingElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_missingElements");
			ObjectHolder.NativeFieldInfoPtr_m_dependentObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_dependentObjects");
			ObjectHolder.NativeFieldInfoPtr_m_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_next");
			ObjectHolder.NativeFieldInfoPtr_m_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_flags");
			ObjectHolder.NativeFieldInfoPtr_m_markForFixupWhenAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_markForFixupWhenAvailable");
			ObjectHolder.NativeFieldInfoPtr_m_valueFixup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_valueFixup");
			ObjectHolder.NativeFieldInfoPtr_m_typeLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_typeLoad");
			ObjectHolder.NativeFieldInfoPtr_m_reachable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, "m_reachable");
			ObjectHolder.NativeMethodInfoPtr__ctor_Internal_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671468);
			ObjectHolder.NativeMethodInfoPtr__ctor_Internal_Void_Object_Int64_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671469);
			ObjectHolder.NativeMethodInfoPtr__ctor_Internal_Void_String_Int64_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671470);
			ObjectHolder.NativeMethodInfoPtr_IncrementDescendentFixups_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671471);
			ObjectHolder.NativeMethodInfoPtr_DecrementFixupsRemaining_Internal_Void_ObjectManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671472);
			ObjectHolder.NativeMethodInfoPtr_RemoveDependency_Internal_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671473);
			ObjectHolder.NativeMethodInfoPtr_AddFixup_Internal_Void_FixupHolder_ObjectManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671474);
			ObjectHolder.NativeMethodInfoPtr_UpdateDescendentDependencyChain_Private_Void_Int32_ObjectManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671475);
			ObjectHolder.NativeMethodInfoPtr_AddDependency_Internal_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671476);
			ObjectHolder.NativeMethodInfoPtr_UpdateData_Internal_Void_Object_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_ObjectManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671477);
			ObjectHolder.NativeMethodInfoPtr_MarkForCompletionWhenAvailable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671478);
			ObjectHolder.NativeMethodInfoPtr_SetFlags_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671479);
			ObjectHolder.NativeMethodInfoPtr_get_IsIncompleteObjectReference_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671480);
			ObjectHolder.NativeMethodInfoPtr_set_IsIncompleteObjectReference_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671481);
			ObjectHolder.NativeMethodInfoPtr_get_RequiresDelayedFixup_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671482);
			ObjectHolder.NativeMethodInfoPtr_get_RequiresValueTypeFixup_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671483);
			ObjectHolder.NativeMethodInfoPtr_get_ValueTypeFixupPerformed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671484);
			ObjectHolder.NativeMethodInfoPtr_set_ValueTypeFixupPerformed_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671485);
			ObjectHolder.NativeMethodInfoPtr_get_HasISerializable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671486);
			ObjectHolder.NativeMethodInfoPtr_get_HasSurrogate_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671487);
			ObjectHolder.NativeMethodInfoPtr_get_CanSurrogatedObjectValueChange_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671488);
			ObjectHolder.NativeMethodInfoPtr_get_CanObjectValueChange_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671489);
			ObjectHolder.NativeMethodInfoPtr_get_DirectlyDependentObjects_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671490);
			ObjectHolder.NativeMethodInfoPtr_get_TotalDependentObjects_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671491);
			ObjectHolder.NativeMethodInfoPtr_get_Reachable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671492);
			ObjectHolder.NativeMethodInfoPtr_set_Reachable_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671493);
			ObjectHolder.NativeMethodInfoPtr_get_TypeLoadExceptionReachable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671494);
			ObjectHolder.NativeMethodInfoPtr_get_TypeLoadException_Internal_get_TypeLoadExceptionHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671495);
			ObjectHolder.NativeMethodInfoPtr_set_TypeLoadException_Internal_set_Void_TypeLoadExceptionHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671496);
			ObjectHolder.NativeMethodInfoPtr_get_ObjectValue_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671497);
			ObjectHolder.NativeMethodInfoPtr_SetObjectValue_Internal_Void_Object_ObjectManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671498);
			ObjectHolder.NativeMethodInfoPtr_get_SerializationInfo_Internal_get_SerializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671499);
			ObjectHolder.NativeMethodInfoPtr_set_SerializationInfo_Internal_set_Void_SerializationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671500);
			ObjectHolder.NativeMethodInfoPtr_get_Surrogate_Internal_get_ISerializationSurrogate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671501);
			ObjectHolder.NativeMethodInfoPtr_get_DependentObjects_Internal_get_LongList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671502);
			ObjectHolder.NativeMethodInfoPtr_set_DependentObjects_Internal_set_Void_LongList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671503);
			ObjectHolder.NativeMethodInfoPtr_get_RequiresSerInfoFixup_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671504);
			ObjectHolder.NativeMethodInfoPtr_set_RequiresSerInfoFixup_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671505);
			ObjectHolder.NativeMethodInfoPtr_get_ValueFixup_Internal_get_ValueTypeFixupInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671506);
			ObjectHolder.NativeMethodInfoPtr_get_CompletelyFixed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671507);
			ObjectHolder.NativeMethodInfoPtr_get_ContainerID_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolder>.NativeClassPtr, 100671508);
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003B50 RID: 15184 RVA: 0x00147A34 File Offset: 0x00145C34
		// (set) Token: 0x06003B51 RID: 15185 RVA: 0x00147A68 File Offset: 0x00145C68
		public unsafe Object m_object
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_object);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_object), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06003B52 RID: 15186 RVA: 0x00147A90 File Offset: 0x00145C90
		// (set) Token: 0x06003B53 RID: 15187 RVA: 0x00147AB8 File Offset: 0x00145CB8
		public unsafe long m_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_id)) = value;
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003B54 RID: 15188 RVA: 0x00147ADC File Offset: 0x00145CDC
		// (set) Token: 0x06003B55 RID: 15189 RVA: 0x00147B04 File Offset: 0x00145D04
		public unsafe int m_missingElementsRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_missingElementsRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_missingElementsRemaining)) = value;
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003B56 RID: 15190 RVA: 0x00147B28 File Offset: 0x00145D28
		// (set) Token: 0x06003B57 RID: 15191 RVA: 0x00147B50 File Offset: 0x00145D50
		public unsafe int m_missingDecendents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_missingDecendents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_missingDecendents)) = value;
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003B58 RID: 15192 RVA: 0x00147B74 File Offset: 0x00145D74
		// (set) Token: 0x06003B59 RID: 15193 RVA: 0x00147BA8 File Offset: 0x00145DA8
		public unsafe SerializationInfo m_serInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_serInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_serInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003B5A RID: 15194 RVA: 0x00147BD0 File Offset: 0x00145DD0
		// (set) Token: 0x06003B5B RID: 15195 RVA: 0x00147C04 File Offset: 0x00145E04
		public unsafe ISerializationSurrogate m_surrogate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_surrogate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISerializationSurrogate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_surrogate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06003B5C RID: 15196 RVA: 0x00147C2C File Offset: 0x00145E2C
		// (set) Token: 0x06003B5D RID: 15197 RVA: 0x00147C60 File Offset: 0x00145E60
		public unsafe FixupHolderList m_missingElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_missingElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FixupHolderList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_missingElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003B5E RID: 15198 RVA: 0x00147C88 File Offset: 0x00145E88
		// (set) Token: 0x06003B5F RID: 15199 RVA: 0x00147CBC File Offset: 0x00145EBC
		public unsafe LongList m_dependentObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_dependentObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LongList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_dependentObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003B60 RID: 15200 RVA: 0x00147CE4 File Offset: 0x00145EE4
		// (set) Token: 0x06003B61 RID: 15201 RVA: 0x00147D18 File Offset: 0x00145F18
		public unsafe ObjectHolder m_next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003B62 RID: 15202 RVA: 0x00147D40 File Offset: 0x00145F40
		// (set) Token: 0x06003B63 RID: 15203 RVA: 0x00147D68 File Offset: 0x00145F68
		public unsafe int m_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_flags)) = value;
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06003B64 RID: 15204 RVA: 0x00147D8C File Offset: 0x00145F8C
		// (set) Token: 0x06003B65 RID: 15205 RVA: 0x00147DB4 File Offset: 0x00145FB4
		public unsafe bool m_markForFixupWhenAvailable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_markForFixupWhenAvailable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_markForFixupWhenAvailable)) = value;
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003B66 RID: 15206 RVA: 0x00147DD8 File Offset: 0x00145FD8
		// (set) Token: 0x06003B67 RID: 15207 RVA: 0x00147E0C File Offset: 0x0014600C
		public unsafe ValueTypeFixupInfo m_valueFixup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_valueFixup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValueTypeFixupInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_valueFixup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003B68 RID: 15208 RVA: 0x00147E34 File Offset: 0x00146034
		// (set) Token: 0x06003B69 RID: 15209 RVA: 0x00147E68 File Offset: 0x00146068
		public unsafe TypeLoadExceptionHolder m_typeLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_typeLoad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeLoadExceptionHolder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_typeLoad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003B6A RID: 15210 RVA: 0x00147E90 File Offset: 0x00146090
		// (set) Token: 0x06003B6B RID: 15211 RVA: 0x00147EB8 File Offset: 0x001460B8
		public unsafe bool m_reachable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_reachable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolder.NativeFieldInfoPtr_m_reachable)) = value;
			}
		}

		// Token: 0x0400322F RID: 12847
		private static readonly IntPtr NativeFieldInfoPtr_m_object;

		// Token: 0x04003230 RID: 12848
		private static readonly IntPtr NativeFieldInfoPtr_m_id;

		// Token: 0x04003231 RID: 12849
		private static readonly IntPtr NativeFieldInfoPtr_m_missingElementsRemaining;

		// Token: 0x04003232 RID: 12850
		private static readonly IntPtr NativeFieldInfoPtr_m_missingDecendents;

		// Token: 0x04003233 RID: 12851
		private static readonly IntPtr NativeFieldInfoPtr_m_serInfo;

		// Token: 0x04003234 RID: 12852
		private static readonly IntPtr NativeFieldInfoPtr_m_surrogate;

		// Token: 0x04003235 RID: 12853
		private static readonly IntPtr NativeFieldInfoPtr_m_missingElements;

		// Token: 0x04003236 RID: 12854
		private static readonly IntPtr NativeFieldInfoPtr_m_dependentObjects;

		// Token: 0x04003237 RID: 12855
		private static readonly IntPtr NativeFieldInfoPtr_m_next;

		// Token: 0x04003238 RID: 12856
		private static readonly IntPtr NativeFieldInfoPtr_m_flags;

		// Token: 0x04003239 RID: 12857
		private static readonly IntPtr NativeFieldInfoPtr_m_markForFixupWhenAvailable;

		// Token: 0x0400323A RID: 12858
		private static readonly IntPtr NativeFieldInfoPtr_m_valueFixup;

		// Token: 0x0400323B RID: 12859
		private static readonly IntPtr NativeFieldInfoPtr_m_typeLoad;

		// Token: 0x0400323C RID: 12860
		private static readonly IntPtr NativeFieldInfoPtr_m_reachable;

		// Token: 0x0400323D RID: 12861
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int64_0;

		// Token: 0x0400323E RID: 12862
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_Int64_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400323F RID: 12863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int64_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_0;

		// Token: 0x04003240 RID: 12864
		private static readonly IntPtr NativeMethodInfoPtr_IncrementDescendentFixups_Private_Void_Int32_0;

		// Token: 0x04003241 RID: 12865
		private static readonly IntPtr NativeMethodInfoPtr_DecrementFixupsRemaining_Internal_Void_ObjectManager_0;

		// Token: 0x04003242 RID: 12866
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDependency_Internal_Void_Int64_0;

		// Token: 0x04003243 RID: 12867
		private static readonly IntPtr NativeMethodInfoPtr_AddFixup_Internal_Void_FixupHolder_ObjectManager_0;

		// Token: 0x04003244 RID: 12868
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDescendentDependencyChain_Private_Void_Int32_ObjectManager_0;

		// Token: 0x04003245 RID: 12869
		private static readonly IntPtr NativeMethodInfoPtr_AddDependency_Internal_Void_Int64_0;

		// Token: 0x04003246 RID: 12870
		private static readonly IntPtr NativeMethodInfoPtr_UpdateData_Internal_Void_Object_SerializationInfo_ISerializationSurrogate_Int64_FieldInfo_Il2CppStructArray_1_Int32_ObjectManager_0;

		// Token: 0x04003247 RID: 12871
		private static readonly IntPtr NativeMethodInfoPtr_MarkForCompletionWhenAvailable_Internal_Void_0;

		// Token: 0x04003248 RID: 12872
		private static readonly IntPtr NativeMethodInfoPtr_SetFlags_Internal_Void_0;

		// Token: 0x04003249 RID: 12873
		private static readonly IntPtr NativeMethodInfoPtr_get_IsIncompleteObjectReference_Internal_get_Boolean_0;

		// Token: 0x0400324A RID: 12874
		private static readonly IntPtr NativeMethodInfoPtr_set_IsIncompleteObjectReference_Internal_set_Void_Boolean_0;

		// Token: 0x0400324B RID: 12875
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresDelayedFixup_Internal_get_Boolean_0;

		// Token: 0x0400324C RID: 12876
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresValueTypeFixup_Internal_get_Boolean_0;

		// Token: 0x0400324D RID: 12877
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueTypeFixupPerformed_Internal_get_Boolean_0;

		// Token: 0x0400324E RID: 12878
		private static readonly IntPtr NativeMethodInfoPtr_set_ValueTypeFixupPerformed_Internal_set_Void_Boolean_0;

		// Token: 0x0400324F RID: 12879
		private static readonly IntPtr NativeMethodInfoPtr_get_HasISerializable_Internal_get_Boolean_0;

		// Token: 0x04003250 RID: 12880
		private static readonly IntPtr NativeMethodInfoPtr_get_HasSurrogate_Internal_get_Boolean_0;

		// Token: 0x04003251 RID: 12881
		private static readonly IntPtr NativeMethodInfoPtr_get_CanSurrogatedObjectValueChange_Internal_get_Boolean_0;

		// Token: 0x04003252 RID: 12882
		private static readonly IntPtr NativeMethodInfoPtr_get_CanObjectValueChange_Internal_get_Boolean_0;

		// Token: 0x04003253 RID: 12883
		private static readonly IntPtr NativeMethodInfoPtr_get_DirectlyDependentObjects_Internal_get_Int32_0;

		// Token: 0x04003254 RID: 12884
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalDependentObjects_Internal_get_Int32_0;

		// Token: 0x04003255 RID: 12885
		private static readonly IntPtr NativeMethodInfoPtr_get_Reachable_Internal_get_Boolean_0;

		// Token: 0x04003256 RID: 12886
		private static readonly IntPtr NativeMethodInfoPtr_set_Reachable_Internal_set_Void_Boolean_0;

		// Token: 0x04003257 RID: 12887
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeLoadExceptionReachable_Internal_get_Boolean_0;

		// Token: 0x04003258 RID: 12888
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeLoadException_Internal_get_TypeLoadExceptionHolder_0;

		// Token: 0x04003259 RID: 12889
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeLoadException_Internal_set_Void_TypeLoadExceptionHolder_0;

		// Token: 0x0400325A RID: 12890
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectValue_Internal_get_Object_0;

		// Token: 0x0400325B RID: 12891
		private static readonly IntPtr NativeMethodInfoPtr_SetObjectValue_Internal_Void_Object_ObjectManager_0;

		// Token: 0x0400325C RID: 12892
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializationInfo_Internal_get_SerializationInfo_0;

		// Token: 0x0400325D RID: 12893
		private static readonly IntPtr NativeMethodInfoPtr_set_SerializationInfo_Internal_set_Void_SerializationInfo_0;

		// Token: 0x0400325E RID: 12894
		private static readonly IntPtr NativeMethodInfoPtr_get_Surrogate_Internal_get_ISerializationSurrogate_0;

		// Token: 0x0400325F RID: 12895
		private static readonly IntPtr NativeMethodInfoPtr_get_DependentObjects_Internal_get_LongList_0;

		// Token: 0x04003260 RID: 12896
		private static readonly IntPtr NativeMethodInfoPtr_set_DependentObjects_Internal_set_Void_LongList_0;

		// Token: 0x04003261 RID: 12897
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresSerInfoFixup_Internal_get_Boolean_0;

		// Token: 0x04003262 RID: 12898
		private static readonly IntPtr NativeMethodInfoPtr_set_RequiresSerInfoFixup_Internal_set_Void_Boolean_0;

		// Token: 0x04003263 RID: 12899
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueFixup_Internal_get_ValueTypeFixupInfo_0;

		// Token: 0x04003264 RID: 12900
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletelyFixed_Internal_get_Boolean_0;

		// Token: 0x04003265 RID: 12901
		private static readonly IntPtr NativeMethodInfoPtr_get_ContainerID_Internal_get_Int64_0;
	}
}
