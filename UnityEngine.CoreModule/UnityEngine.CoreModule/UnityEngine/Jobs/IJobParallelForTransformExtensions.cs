using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;

namespace UnityEngine.Jobs
{
	// Token: 0x020006BD RID: 1725
	public static class IJobParallelForTransformExtensions : Object
	{
		// Token: 0x06002403 RID: 9219 RVA: 0x00072CC8 File Offset: 0x00070EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836938, RefRangeEnd = 836939, XrefRangeStart = 836935, XrefRangeEnd = 836938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Unity.Jobs.JobHandle Schedule<T>(this T jobData, TransformAccessArray transforms, Unity.Jobs.JobHandle dependsOn = default(Unity.Jobs.JobHandle)) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = jobData;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref jobData;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transforms;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dependsOn;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IJobParallelForTransformExtensions.MethodInfoStoreGeneric_Schedule_Public_Static_JobHandle_T_TransformAccessArray_JobHandle_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00072D84 File Offset: 0x00070F84
		// Note: this type is marked as 'beforefieldinit'.
		static IJobParallelForTransformExtensions()
		{
			Il2CppClassPointerStore<IJobParallelForTransformExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Jobs", "IJobParallelForTransformExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IJobParallelForTransformExtensions>.NativeClassPtr);
			IJobParallelForTransformExtensions.NativeMethodInfoPtr_Schedule_Public_Static_JobHandle_T_TransformAccessArray_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJobParallelForTransformExtensions>.NativeClassPtr, 100665990);
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x000039F2 File Offset: 0x00001BF2
		public IJobParallelForTransformExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001619 RID: 5657
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Public_Static_JobHandle_T_TransformAccessArray_JobHandle_0;

		// Token: 0x020006BE RID: 1726
		public sealed class TransformParallelForLoopStruct<T> : ValueType where T : new()
		{
			// Token: 0x06002406 RID: 9222 RVA: 0x00072DC0 File Offset: 0x00070FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836894, XrefRangeEnd = 836915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr Initialize()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeMethodInfoPtr_Initialize_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002407 RID: 9223 RVA: 0x00072E04 File Offset: 0x00071004
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836915, XrefRangeEnd = 836935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Execute(ref T jobData, IntPtr jobData2, IntPtr bufferRangePatchData, ref Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex)
			{
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = IL2CPP.Il2CppObjectBaseToPtr(jobData);
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jobData2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferRangePatchData;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ranges;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jobIndex;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeMethodInfoPtr_Execute_Public_Static_Void_byref_T_IntPtr_IntPtr_byref_JobRanges_Int32_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				jobData = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			}

			// Token: 0x06002408 RID: 9224 RVA: 0x00072EC0 File Offset: 0x000710C0
			// Note: this type is marked as 'beforefieldinit'.
			static TransformParallelForLoopStruct()
			{
				Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IJobParallelForTransformExtensions>.NativeClassPtr, "TransformParallelForLoopStruct`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr);
				IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeFieldInfoPtr_jobReflectionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr, "jobReflectionData");
				IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeMethodInfoPtr_Initialize_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr, 100665991);
				IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeMethodInfoPtr_Execute_Public_Static_Void_byref_T_IntPtr_IntPtr_byref_JobRanges_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr, 100665992);
			}

			// Token: 0x06002409 RID: 9225 RVA: 0x00004B12 File Offset: 0x00002D12
			public TransformParallelForLoopStruct(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600240A RID: 9226 RVA: 0x00072F62 File Offset: 0x00071162
			public TransformParallelForLoopStruct()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr))
			{
			}

			// Token: 0x1700057D RID: 1405
			// (get) Token: 0x0600240B RID: 9227 RVA: 0x00072F74 File Offset: 0x00071174
			// (set) Token: 0x0600240C RID: 9228 RVA: 0x00072F92 File Offset: 0x00071192
			public unsafe static IntPtr jobReflectionData
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeFieldInfoPtr_jobReflectionData, (void*)(&intPtr));
					return intPtr;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.NativeFieldInfoPtr_jobReflectionData, (void*)(&value));
				}
			}

			// Token: 0x0400161A RID: 5658
			private static readonly IntPtr NativeFieldInfoPtr_jobReflectionData;

			// Token: 0x0400161B RID: 5659
			private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_IntPtr_0;

			// Token: 0x0400161C RID: 5660
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Static_Void_byref_T_IntPtr_IntPtr_byref_JobRanges_Int32_0;

			// Token: 0x020006BF RID: 1727
			public sealed class TransformJobData : ValueType
			{
				// Token: 0x0600240D RID: 9229 RVA: 0x00072FA4 File Offset: 0x000711A4
				// Note: this type is marked as 'beforefieldinit'.
				static TransformJobData()
				{
					Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr, "TransformJobData"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData>.NativeClassPtr);
					IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData.NativeFieldInfoPtr_TransformAccessArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData>.NativeClassPtr, "TransformAccessArray");
					IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData.NativeFieldInfoPtr_IsReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData>.NativeClassPtr, "IsReadOnly");
				}

				// Token: 0x0600240E RID: 9230 RVA: 0x00004B12 File Offset: 0x00002D12
				public TransformJobData(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600240F RID: 9231 RVA: 0x00073032 File Offset: 0x00071232
				public TransformJobData()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData>.NativeClassPtr))
				{
				}

				// Token: 0x1700057E RID: 1406
				// (get) Token: 0x06002410 RID: 9232 RVA: 0x00073044 File Offset: 0x00071244
				// (set) Token: 0x06002411 RID: 9233 RVA: 0x0007306C File Offset: 0x0007126C
				public unsafe IntPtr TransformAccessArray
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData.NativeFieldInfoPtr_TransformAccessArray);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData.NativeFieldInfoPtr_TransformAccessArray)) = value;
					}
				}

				// Token: 0x1700057F RID: 1407
				// (get) Token: 0x06002412 RID: 9234 RVA: 0x00073090 File Offset: 0x00071290
				// (set) Token: 0x06002413 RID: 9235 RVA: 0x000730B8 File Offset: 0x000712B8
				public unsafe int IsReadOnly
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData.NativeFieldInfoPtr_IsReadOnly);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.TransformJobData.NativeFieldInfoPtr_IsReadOnly)) = value;
					}
				}

				// Token: 0x0400161D RID: 5661
				private static readonly IntPtr NativeFieldInfoPtr_TransformAccessArray;

				// Token: 0x0400161E RID: 5662
				private static readonly IntPtr NativeFieldInfoPtr_IsReadOnly;
			}

			// Token: 0x020006C0 RID: 1728
			public sealed class ExecuteJobFunction : MulticastDelegate
			{
				// Token: 0x06002414 RID: 9236 RVA: 0x000730DC File Offset: 0x000712DC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ExecuteJobFunction(Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06002415 RID: 9237 RVA: 0x00073154 File Offset: 0x00071354
				[CallerCount(0)]
				public unsafe void Invoke(ref T jobData, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref Unity.Jobs.LowLevel.Unsafe.JobRanges ranges, int jobIndex)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					IntPtr intPtr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
						ref IntPtr ptr2 = ref *ptr;
						intPtr = IL2CPP.Il2CppObjectBaseToPtr(jobData);
						ptr2 = &intPtr;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalPtr;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferRangePatchData;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ranges;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jobIndex;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_T_IntPtr_IntPtr_byref_JobRanges_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					jobData = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				}

				// Token: 0x06002416 RID: 9238 RVA: 0x0007321C File Offset: 0x0007141C
				// Note: this type is marked as 'beforefieldinit'.
				static ExecuteJobFunction()
				{
					Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>>.NativeClassPtr, "ExecuteJobFunction"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction>.NativeClassPtr, 100665993);
					IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_T_IntPtr_IntPtr_byref_JobRanges_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IJobParallelForTransformExtensions.TransformParallelForLoopStruct<T>.ExecuteJobFunction>.NativeClassPtr, 100665994);
				}

				// Token: 0x06002417 RID: 9239 RVA: 0x00004D24 File Offset: 0x00002F24
				public ExecuteJobFunction(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0400161F RID: 5663
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x04001620 RID: 5664
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_T_IntPtr_IntPtr_byref_JobRanges_Int32_0;
			}
		}

		// Token: 0x020006C1 RID: 1729
		private sealed class MethodInfoStoreGeneric_Schedule_Public_Static_JobHandle_T_TransformAccessArray_JobHandle_0<T>
		{
			// Token: 0x04001621 RID: 5665
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IJobParallelForTransformExtensions.NativeMethodInfoPtr_Schedule_Public_Static_JobHandle_T_TransformAccessArray_JobHandle_0, Il2CppClassPointerStore<IJobParallelForTransformExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
